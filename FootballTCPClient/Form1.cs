using System.Text.Json;
using System.Threading.Tasks;
using FootballTCPServer;
using FootballTCPServer.Models;

namespace FootballTCPClient
{
    public partial class Form1 : Form
    {
        MyTCPClient client;
        string tabelType;
        public Form1()
        {
            InitializeComponent();
            tabelType = "Team";
            try
            {
                client = new MyTCPClient();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void UpdateData_Click(object sender, EventArgs e)
        {
            if(Input.Text == string.Empty)
            {
                MessegFormat messeg = new MessegFormat
                {
                    Action = "GET",
                    Tabel = "Teams",
                    Messeg = "0"
                };
                await client.SendMessegAsync(messeg);
                MessegFormat answer = await client.GetMessegAsync();
                var teams = JsonSerializer.Deserialize<IEnumerable<FootballTeamsEntity>>(answer.Messeg);
                GridWorker.GridInsertTeams(OutputGrid, teams);
                tabelType = "Team";
            }
            else
            {
                MessegFormat messeg = new MessegFormat
                {
                    Action = "SEARCH",
                    Tabel = "Teams",
                    Messeg = Input.Text
                };
                Input.Text = string.Empty;
                await client.SendMessegAsync(messeg);
                MessegFormat answer = await client.GetMessegAsync();
                var teams = JsonSerializer.Deserialize<IEnumerable<FootballTeamsEntity>>(answer.Messeg);
                GridWorker.GridInsertTeams(OutputGrid, teams);
                tabelType = "Team";
            }
        }


        private async void OutputGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Получаем кликнутую строку
            DataGridViewRow clickedRow = OutputGrid.Rows[e.RowIndex];

            // Пример: получаем ID из скрытой колонки
            var id = clickedRow.Cells["ID"].Value;
            // Игнорируем клик по заголовку
            if (tabelType == "Team")
            {
                tabelType = "Player";
                

                MessegFormat messeg = new MessegFormat
                {
                    Action = "GET",
                    Tabel = "Players",
                    Messeg = id.ToString()
                };
                await client.SendMessegAsync(messeg);
                MessegFormat answer = await client.GetMessegAsync();
                var players = JsonSerializer.Deserialize<IEnumerable<FootballPlayerEntity>>(answer.Messeg);
                GridWorker.GridInsertPlayers(OutputGrid, players);
            }
            else if(tabelType == "Player")
            {
                MessageBox.Show(clickedRow.Cells["Description"].Value.ToString());
            }
            
        }
    }
}
