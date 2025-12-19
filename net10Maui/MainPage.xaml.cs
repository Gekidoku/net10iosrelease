namespace net10Maui;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		this.BindingContext = new ViewModels.MyVM();
		InitializeComponent();

		var myStack = new StackLayout();
		var myEditor = new Editor()
		{
			HeightRequest = 200,
			WidthRequest = 300
		};
		myEditor.SetBinding(Editor.TextProperty, "MyText");
		myStack.Children.Add(myEditor);
		this.Content = myStack;
		

	}

	
}
