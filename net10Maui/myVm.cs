using System.ComponentModel;
namespace net10Maui.ViewModels
{
    
    public partial class MyVM : INotifyPropertyChanged
    {
        private Timer timer;
        public string MyText {get{return _myText;} set{ _myText=value; OnPropertyChanged(nameof(MyText)); RestartTimer();}}
        private string _myText{get;set;}
        public MyVM()
        {
            
        }
        private void RestartTimer()
        {

            timer ??= new(_ => MainThread.BeginInvokeOnMainThread(() => Update()));
            timer.Change(1000, Timeout.Infinite);

        }
        public async void Update()
        {
            await App.Current.MainPage.DisplayAlertAsync("Timer", "Timer elapsed", "OK");
            
        }
         protected void OnPropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }
        public event PropertyChangedEventHandler PropertyChanged;
    }
   
}