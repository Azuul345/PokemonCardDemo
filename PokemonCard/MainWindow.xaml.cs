using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PokemonCard
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PokemonCardModel _pickachu;
        private PokemonCardModel _charmander;
        private PokemonCardModel _squirtle;
        public MainWindow()
        {
            InitializeComponent();

             _pickachu = new PokemonCardModel
            {
                Name = "Pikachu",
                HP = "80 ⚡",
                Subinfo = "Pikachu is a cool guy, heavy and short",
                ElementType = ElementType.Electric,
                Attack =
                {
                    new PokemonAttack
                    {
                        Name = "Lightning Bolt",
                        Damage = "79",
                        Description = "pzzz",
                        ElementType = ElementType.Electric,
                    },
                    new PokemonAttack
                    {
                        Name = "Quick Attack",
                        Damage = "20",
                        Description = "Quick as fuck",
                        ElementType = ElementType.Electric,
                    }
                },
                Weakness = "Rock",
                Resistance = "Water",
                Retreat = "Go home",
                SetNumber = "19/151",
                FooterText = "Something something something",
                Rarity = "DOT"

            };
            _squirtle = new PokemonCardModel
            {
                Name = "Squirtle",
                HP = "90",
                Subinfo = "Squirle wet boi",
                ElementType = ElementType.Water,
                Attack =
                {
                    new PokemonAttack
                    {
                        Name = "Water gun",
                        Damage = "50",
                        Description = "wet",
                        ElementType = ElementType.Water,
                    },
                    new PokemonAttack
                    {
                        Name = "Water pew",
                        Damage = "60",
                        Description = "Wet things",
                        ElementType = ElementType.Water,
                    }
                },
                Weakness = "Electric",
                Resistance = "Fire",
                Retreat = "Run home",
                SetNumber = "7/151",
                FooterText = "some some some",
                Rarity = "Dot"
            };

            _charmander = new PokemonCardModel
            {
                Name = "Charmander",
                HP = "85",
                Subinfo = "Hot boi",
                ElementType = ElementType.Fire,
                Attack = 
                {
                    new PokemonAttack
                    {
                        Name = "Fire bolt",
                        Damage = "65",
                        Description = "hot cake",
                        ElementType = ElementType.Fire,
                    },
                    new PokemonAttack
                    {
                        Name = "Fire slap",
                        Damage = "60",
                        Description = "fire bitch slap",
                        ElementType = ElementType.Fire,
                    }
                },
                Weakness = "Water",
                Resistance = "Grass",
                Retreat = "Crawl home",
                SetNumber = "4/151",
                FooterText = "fire fire fire ",
                Rarity = "dot"
            };


            SetUpWindow(_pickachu);
            //DataContext = pokemonCardModel; ;l;mk

        }

        public void OpenSelectionWindowClick(object sender, RoutedEventArgs e)
        {
            var picker = new SelectionWindow(_pickachu, _charmander, _squirtle){ Owner = this};
            if (picker.ShowDialog() == true)
            {
                SetUpWindow(picker.SelectedPokemon);
            }

        }

        public void SetUpWindow(PokemonCardModel pokemon)
        {
            NameTextBlock.Text = pokemon.Name;
            HPTextblock.Text = pokemon.HP;
            SubInfoText.Text = pokemon.Subinfo;

            Attack1IconTextBlock.Text = pokemon.Attack[0].ElementType.ToString();
            Attack1Name1block.Text = pokemon.Attack[0].Name;
            Attack1DamageTextBlock1.Text = pokemon.Attack[0].Damage;
            Attack1Description1TextBlock.Text = pokemon.Attack[0].Description;

            Attack2IconTextBlock.Text = pokemon.Attack[1].ElementType.ToString();
            AttackName2NameTextBlock.Text = pokemon.Attack[1].Name;
            Attack2DamageTextblock.Text = pokemon.Attack[1].Damage;
            Attack2descriptionTextBlock.Text = pokemon.Attack[1].Description;

            WeaknesTextBlock.Text = pokemon.Weakness;
            ResistancetextBlock.Text = pokemon.Resistance;
            RetreatTextBlock.Text = pokemon.Retreat;

            SetTextBlock.Text = pokemon.SetNumber;
            CopyTextblock.Text = pokemon.FooterText;
            QuoteTextBlock.Text = pokemon.Rarity;
           
        }
    }
}