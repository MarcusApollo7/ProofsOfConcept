//Code for GameScreen
using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using RenderingLibrary.Graphics;
using System.Linq;
using UnbornQueen.Components.GameScreenComps;
using UnbornQueen.Components.SharedComps;
namespace UnbornQueen.Screens;
partial class GameScreen : global::Gum.Forms.Controls.FrameworkElement
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::MonoGameGum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetElementSave("GameScreen") ?? throw new System.InvalidOperationException("Could not find an element named GameScreen - did you forget to load a Gum project?");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new GameScreen(visual);
            visual.Width = 0;
            visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            visual.Height = 0;
            visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(GameScreen)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("GameScreen", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public GameWindow GameWindowInstance { get; protected set; }
    public SideBar SideBarInstance { get; protected set; }
    public BottomBar BottomBarInstance { get; protected set; }
    public SelectedObjectBox SelectedObjectBoxInstance { get; protected set; }
    public HealthBar HealthBarInstance { get; protected set; }
    public PotraitBox PotraitBoxInstance { get; protected set; }

    public GameScreen(InteractiveGue visual) : base(visual)
    {
    }
    public GameScreen()
    {



    }
    protected override void ReactToVisualChanged()
    {
        base.ReactToVisualChanged();
        GameWindowInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<GameWindow>(this.Visual,"GameWindowInstance");
        SideBarInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<SideBar>(this.Visual,"SideBarInstance");
        BottomBarInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<BottomBar>(this.Visual,"BottomBarInstance");
        SelectedObjectBoxInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<SelectedObjectBox>(this.Visual,"SelectedObjectBoxInstance");
        HealthBarInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<HealthBar>(this.Visual,"HealthBarInstance");
        PotraitBoxInstance = global::Gum.Forms.GraphicalUiElementFormsExtensions.TryGetFrameworkElementByName<PotraitBox>(this.Visual,"PotraitBoxInstance");
        CustomInitialize();
    }
    //Not assigning variables because Object Instantiation Type is set to By Name rather than Fully In Code
    partial void CustomInitialize();
}
