namespace MatchingGame
{
    public partial class Facil : Form
    {

        Image[] pokemon = {
            Properties.Resources.abra,
            Properties.Resources.articuno,
            Properties.Resources.bellsprout,
            Properties.Resources.bulbasaur,
            Properties.Resources.caterpie,
            Properties.Resources.charmander,
            Properties.Resources.charmander__2_,
            Properties.Resources.dratini,
            Properties.Resources.eevee,
            Properties.Resources.jigglypuff,
            Properties.Resources.mankey,
            Properties.Resources.meowth,
            Properties.Resources.mew,
            Properties.Resources.pidgey,
            Properties.Resources.pikachu,
            Properties.Resources.psyduck,
            Properties.Resources.rattata,
            Properties.Resources.snorlax,
            Properties.Resources.squirtle,
            Properties.Resources.venonat,
            Properties.Resources.weedle
        };

        int[] index = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5 };
        Button firstPokemon;
        int firstIndex, found, movement;

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            found = 0;
            movement = 0;
            tableLayoutPanel1.Enabled = true;

            // Reativa o botão de ajuda
            ajudaToolStripMenuItem.Enabled = true;

            // Reinicializa todos os botões
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button)
                {
                    button.Visible = true;
                    button.Enabled = true;
                    button.BackgroundImage = null;
                }
            }

            updateCards();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            updateCards();
        }

        private void updateCards()
        {
            Random rnd = new Random();

            // Use o comprimento real do array 'index' para evitar exceções
            for (int i = 0; i < index.Length; i++)
            {
                int number = rnd.Next(0, index.Length);
                int temp = index[i];
                index[i] = index[number];
                index[number] = temp;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            button.Enabled = false;

            int buttonNo = int.Parse(button.Name.Substring(6));
            // Verificação de limites do array
            if (buttonNo < 1 || buttonNo > index.Length)
            {
                MessageBox.Show("Botão inválido ou fora do intervalo permitido.");
                button.Enabled = true;
                return;
            }

            int indexNo = index[buttonNo - 1];
            button.BackgroundImage = pokemon[indexNo];
            button.Refresh();

            if (firstPokemon == null)
            {
                firstPokemon = button;
                firstIndex = indexNo;
                movement++;
            }
            else
            {
                System.Threading.Thread.Sleep(1000); // Espera 1 segundo

                if (firstIndex == indexNo)
                {
                    // Par encontrado - mantém as cartas visíveis e desativa
                    firstPokemon.Enabled = false;
                    button.Enabled = false;
                    found++;

                    if (found == 6)
                    {
                        MessageBox.Show("Parabéns! " + movement + " Você terminou a parada...");
                        tableLayoutPanel1.Enabled = false;
                    }
                }
                else
                {
                    // Par errado - vira de volta
                    firstPokemon.BackgroundImage = null;
                    button.BackgroundImage = null;

                    // Reativa os botões
                    firstPokemon.Enabled = true;
                    button.Enabled = true;
                }

                // Reseta para próxima jogada
                firstPokemon = null;
            }
        }


        public Facil()
        {
            InitializeComponent();
            updateCards();
        }


        private void Back_button_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void retornarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        private async void ajudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button && button.Enabled)
                {
                    int buttonNo = int.Parse(button.Name.Substring(6));
                    int indexNo = index[buttonNo - 1];
                    button.BackgroundImage = pokemon[indexNo];
                }
            }

            // Aguarda 1 segundo
            await Task.Delay(1000);

            // Esconde novamente as cartas não encontradas
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button && button.Enabled)
                {
                    button.BackgroundImage = null;
                }
            }

            // Desabilita o botão de ajuda após o uso
            ajudaToolStripMenuItem.Enabled = false;
        }
    }
}
    

