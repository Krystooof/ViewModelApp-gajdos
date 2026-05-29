using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ViewModelApp_gajdos.Classes.Model;

namespace ViewModelApp_gajdos.Classes.ViewModel
{
    public class KomponentViewModel : INotifyPropertyChanged
    {

        private List<Komponent> _vsechnyKomponenty = new List<Komponent>();
        //Seznam (list) ale hned se přepíše i ve view
        public ObservableCollection<Komponent> filtrovaneKomponenty { get; set; }  = 
            new ObservableCollection<Komponent>();
        //

        public KomponentViewModel() 
        {
            PridejKomponentCommand = new RelayCommand(PridejKomponent, MuzePridat);
        }

        private bool MuzePridat()
        {
            return !string.IsNullOrWhiteSpace(Nazev) && _novaCena > 0;
        }

        private string _novyNazev;
        private int _novaCena;
        //custom get set
        public string Nazev
        {
            get => _novyNazev;
            set { _novyNazev = value; OnPropertyChanged(); }
        }
        public int Cena
        {
            get => _novaCena;
            set { _novaCena = value; OnPropertyChanged(); }
        }
        //

        public ICommand PridejKomponentCommand { get; set; }

        private void PridejKomponent()
        {
            _vsechnyKomponenty.Add(new Komponent(Nazev, Cena));

        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string property = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }
    }
}
