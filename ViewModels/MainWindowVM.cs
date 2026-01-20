using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace PercentWidget.ViewModels
{
    public class MainWindowVM : BaseVM
    {
        public MainWindowVM()
        {
            CurrentDateTime = DateTime.Now;

            StartTimer();
        }


        private static DateTime _now = DateTime.Now;
        
        private DateTime _endDateTime = new DateTime(_now.Year, 12, 31, 23, 59, 59);

        public TimeSpan timeLeft;

        private DispatcherTimer _timer;




        public DateTime CurrentDateTime 
        { 
            get => _currentDateTime; 
            set 
            { 
                _currentDateTime = value;
                OnPropertyChanged(nameof(CurrentDateTime));
            } 
        }
        private DateTime _currentDateTime;

        public float PercentDateTime
        {
            get => _percentDateTime;
            set
            {
                _percentDateTime = value;
                OnPropertyChanged(nameof(PercentDateTime));
            }
        }

        private float _percentDateTime;


        private float DateTimeTransfer()
        {
            TimeSpan remainTime = _endDateTime - DateTime.Now;

            float remainHours = (float)remainTime.TotalHours;

            return remainHours;
        }

        private float RemainTimePercent()
        {

        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer() { Interval = TimeSpan.FromSeconds(1)};

            _timer.Tick += (s, e) => CurrentDateTime = DateTime.Now;

            _timer.Start();
        }

    }
}
