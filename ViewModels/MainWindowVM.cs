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

        private DispatcherTimer _timer;

        private int _daysInYear = DateTime.IsLeapYear(DateTime.Now.Year) ? 366 : 365;



        public DateTime CurrentDateTime 
        { 
            get => _currentDateTime; 
            set 
            { 
                _currentDateTime = value;
                OnPropertyChanged(nameof(CurrentDateTime));
                RemainTimePercent();
            } 
        }
        private DateTime _currentDateTime;

        public decimal PercentDateTime
        {
            get => _percentDateTime;
            set
            {
                _percentDateTime = value;
                OnPropertyChanged(nameof(PercentDateTime));
            }
        }

        private decimal _percentDateTime;


        private decimal DateTimeTransfer()
        {
            TimeSpan remainTime = _endDateTime - DateTime.Now;

            decimal remainHours = (decimal)remainTime.TotalHours;

            return remainHours;
        }

        private void RemainTimePercent()
        {
            decimal remainHours = DateTimeTransfer();

            decimal percentRemain = (remainHours / (24 * _daysInYear)) * 100;

            PercentDateTime = percentRemain;
        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer() { Interval = TimeSpan.FromSeconds(1)};

            _timer.Tick += (s, e) => CurrentDateTime = DateTime.Now;

            _timer.Start();
        }

    }
}
