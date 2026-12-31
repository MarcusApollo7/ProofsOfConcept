using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public sealed class EconomicMap
{
    private const float NodeMarkerHalfSize = 0.12f;
    private readonly Color EconNodeColor  = Color.Yellow;
    private readonly Color CenterColor = Color.Red;
    private readonly Color HighlightColor = Color.Cyan;
    private readonly Color PlaneColor = Color.GreenYellow * 0.5f;
    private readonly Color SecondaryPlaneColor = Color.Orange * 0.5f;
    private readonly VertexPositionColor[] _connections;

    public sealed record EconNode(string Id, string Name, Vector3 Position) : ISelectable
    {
        public SelectionData GetSelectionData() => new(
            Name,
            "Economic map location",
            [$"ID: {Id}", $"Position: {Position.X:0.##}, {Position.Y:0.##}, {Position.Z:0.##}"]);

        public void HandleInput()
        {
        }
    }
    public sealed record EconConnection(string FromId, string ToId, bool Bidirectional, float Cost);

    public IReadOnlyList<EconNode> Nodes { get; }
    public IReadOnlyList<EconConnection> Connections { get; }

    private sealed class EconMapDefinition
    {
        public EconNodeDefinition[] Nodes { get; set; }
    }

    private sealed class EconNodeDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }

    private sealed class EconConnectionDefinition
    {
        public string From { get; set; }
        public string To { get; set; }
        public bool Bidirectional { get; set; }
        public float Cost { get; set; }
    }

    private sealed class GeneratedConnectionDefinition
    {
        public string From { get; init; }
        public string To { get; init; }
        public bool Bidirectional { get; init; }
        public float Cost { get; init; }
    }

    private EconomicMap(
        IReadOnlyList<EconNode> nodes,
        IReadOnlyList<EconConnection> mapConnections,
        VertexPositionColor[] connections)
    {
        Nodes = nodes;
        Connections = mapConnections;
        _connections = connections;
    }

    public static EconomicMap Load(ContentManager content, string nodeFileName, string connectionFileName)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeFileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionFileName);

        JsonSerializerOptions serializerOptions = new() { PropertyNameCaseInsensitive = true };
        string nodeFilePath = Path.Combine(content.RootDirectory, "Data", nodeFileName);
        using Stream nodeStream = TitleContainer.OpenStream(nodeFilePath);
        EconMapDefinition map = JsonSerializer.Deserialize<EconMapDefinition>(nodeStream, serializerOptions);
        if (map?.Nodes == null)
            throw new InvalidDataException($"Economic map file '{nodeFileName}' must contain a Nodes array.");

        string connectionFilePath = Path.Combine(content.RootDirectory, "Data", connectionFileName);
        using Stream connectionStream = TitleContainer.OpenStream(connectionFilePath);
        EconConnectionDefinition[] connections = JsonSerializer.Deserialize<EconConnectionDefinition[]>(
            connectionStream,
            serializerOptions)
            ?? throw new InvalidDataException($"Economic connection file '{connectionFileName}' must contain a JSON array.");

        Dictionary<string, Vector3> positionsById = new(StringComparer.OrdinalIgnoreCase);
        List<EconNode> nodes = new(map.Nodes.Length);
        foreach (EconNodeDefinition node in map.Nodes)
        {
            if (node == null || string.IsNullOrWhiteSpace(node.Id) ||
                string.IsNullOrWhiteSpace(node.Name) ||
                !float.IsFinite(node.X) || !float.IsFinite(node.Y) || !float.IsFinite(node.Z))
            {
                throw new InvalidDataException($"Economic map file '{nodeFileName}' contains a node with invalid data.");
            }

            Vector3 position = new(node.X, node.Y, node.Z);
            if (!positionsById.TryAdd(node.Id, position))
                throw new InvalidDataException($"Economic map file '{nodeFileName}' contains duplicate node ID '{node.Id}'.");
            nodes.Add(new EconNode(node.Id, node.Name, position));
        }

        List<EconConnection> mapConnections = new(connections.Length);
        List<VertexPositionColor> connectionVertices = new(connections.Length * 2);
        foreach (EconConnectionDefinition connection in connections)
        {
            if (connection == null || string.IsNullOrWhiteSpace(connection.From) ||
                string.IsNullOrWhiteSpace(connection.To) ||
                string.Equals(connection.From, connection.To, StringComparison.OrdinalIgnoreCase) ||
                !float.IsFinite(connection.Cost) || connection.Cost < 0)
            {
                throw new InvalidDataException($"Economic connection file '{connectionFileName}' contains an invalid connection.");
            }

            if (!positionsById.TryGetValue(connection.From, out Vector3 fromPosition))
                throw new InvalidDataException($"Connection references unknown node ID '{connection.From}' in '{connectionFileName}'.");
            if (!positionsById.TryGetValue(connection.To, out Vector3 toPosition))
                throw new InvalidDataException($"Connection references unknown node ID '{connection.To}' in '{connectionFileName}'.");

            mapConnections.Add(new EconConnection(
                connection.From,
                connection.To,
                connection.Bidirectional,
                connection.Cost));
            connectionVertices.Add(new VertexPositionColor(fromPosition, Color.LightGreen));
            connectionVertices.Add(new VertexPositionColor(toPosition, Color.LightGreen));
        }

        return new EconomicMap(
            nodes.AsReadOnly(),
            mapConnections.AsReadOnly(),
            connectionVertices.ToArray());
    }

    public string GenerateConnectionsJson(float maxDistance)
    {
        if (!float.IsFinite(maxDistance) || maxDistance < 0)
            throw new ArgumentOutOfRangeException(nameof(maxDistance), "Maximum connection distance must be finite and non-negative.");

        List<GeneratedConnectionDefinition> generatedConnections = [];
        for (int i = 0; i < Nodes.Count; i++)
        {
            for (int j = i + 1; j < Nodes.Count; j++)
            {
                EconNode from = Nodes[i];
                EconNode to = Nodes[j];
                float distance = Vector3.Distance(from.Position, to.Position);
                if (distance <= maxDistance)
                {
                    generatedConnections.Add(new GeneratedConnectionDefinition
                    {
                        From = from.Id,
                        To = to.Id,
                        Bidirectional = true,
                        Cost = distance
                    });
                }
            }
        }

        return JsonSerializer.Serialize(generatedConnections, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }

    public void Draw(GraphicsDevice device, BasicEffect effect, string highlightedNodeId = null)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(effect);

        List<VertexPositionColor> nodeMarkers = new(Nodes.Count * 6);
        foreach (EconNode node in Nodes)
        {
            Color markerColor = string.Equals(node.Id, highlightedNodeId, StringComparison.OrdinalIgnoreCase)
                ? HighlightColor
                : node.Position == Vector3.Zero ? CenterColor : EconNodeColor;
            AddMarkerAxis(nodeMarkers, node.Position, Vector3.UnitX, markerColor);
            AddMarkerAxis(nodeMarkers, node.Position, Vector3.UnitY, markerColor);
            AddMarkerAxis(nodeMarkers, node.Position, Vector3.UnitZ, markerColor);
        }
        VertexPositionColor[] markerVertices = nodeMarkers.ToArray();

        VertexPositionColor[] planes =
        [
            // Quad at x = -2.5
            new(new Vector3(-2.5f, -5f, -5f), PlaneColor),
            new(new Vector3(-2.5f,  5f, -5f), PlaneColor),
            new(new Vector3(-2.5f,  5f,  5f), PlaneColor),
            new(new Vector3(-2.5f, -5f, -5f), PlaneColor),
            new(new Vector3(-2.5f,  5f,  5f), PlaneColor),
            new(new Vector3(-2.5f, -5f,  5f), PlaneColor),

            // Quad at x = 2.5
            new(new Vector3( 2.5f, -5f, -5f), SecondaryPlaneColor),
            new(new Vector3( 2.5f,  5f, -5f), SecondaryPlaneColor),
            new(new Vector3( 2.5f,  5f,  5f), SecondaryPlaneColor),
            new(new Vector3( 2.5f, -5f, -5f), SecondaryPlaneColor),
            new(new Vector3( 2.5f,  5f,  5f), SecondaryPlaneColor),
            new(new Vector3( 2.5f, -5f,  5f), SecondaryPlaneColor)
        ];
        foreach (EffectPass pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            device.DrawUserPrimitives(
                PrimitiveType.TriangleList,
                planes,
                0,
                4);
            if (_connections.Length > 0)
            {
                device.DrawUserPrimitives(
                    PrimitiveType.LineList,
                    _connections,
                    0,
                    _connections.Length / 2);
            }

            if (markerVertices.Length > 0)
            {
                device.DrawUserPrimitives(
                    PrimitiveType.LineList,
                    markerVertices,
                    0,
                    markerVertices.Length / 2);
            }
        }
    }

    private static void AddMarkerAxis(
        List<VertexPositionColor> vertices,
        Vector3 position,
        Vector3 axis,
        Color color)
    {
        Vector3 offset = axis * NodeMarkerHalfSize;
        vertices.Add(new VertexPositionColor(position - offset, color));
        vertices.Add(new VertexPositionColor(position + offset, color));
    }
}
