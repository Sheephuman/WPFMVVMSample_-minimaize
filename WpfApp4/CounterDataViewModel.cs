using System.ComponentModel;

namespace WpfApp4
{
    public class CounterData : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;


        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        private string _userText = string.Empty;
        public string UserText
        {
            get { return _userText; }
            set
            {
                if (_userText != value)
                {
                    _userText = value;
                    OnPropertyChanged(nameof(UserText));
                }
            }
        }


    }
}

