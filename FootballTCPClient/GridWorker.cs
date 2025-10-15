using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballTCPServer.Models;

namespace FootballTCPClient
{
    internal static class GridWorker
    {
        public static void GridToPlayerFormat(DataGridView dgv)
        {
            dgv.Columns.Clear();
            // 0. ID (скрытая)
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.HeaderText = "ID";
            idColumn.Name = "ID";
            idColumn.Visible = false;
            dgv.Columns.Add(idColumn);

            // 1. Имя
            DataGridViewTextBoxColumn firstNameColumn = new DataGridViewTextBoxColumn();
            firstNameColumn.HeaderText = "First Name";
            firstNameColumn.Name = "FirstName";
            dgv.Columns.Add(firstNameColumn);

            // 2. Фамилия
            DataGridViewTextBoxColumn lastNameColumn = new DataGridViewTextBoxColumn();
            lastNameColumn.HeaderText = "Last Name";
            lastNameColumn.Name = "LastName";
            dgv.Columns.Add(lastNameColumn);

            // 3. Возраст
            DataGridViewTextBoxColumn ageColumn = new DataGridViewTextBoxColumn();
            ageColumn.HeaderText = "Age";
            ageColumn.Name = "Age";
            dgv.Columns.Add(ageColumn);

            // 4. Описание
            DataGridViewTextBoxColumn descColumn = new DataGridViewTextBoxColumn();
            descColumn.HeaderText = "Description";
            descColumn.Name = "Description";
            dgv.Columns.Add(descColumn);
        }

        public static void GridToTeamFormat(DataGridView dgv)
        {
            dgv.Columns.Clear();
            // 0. ID (скрытая)
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.HeaderText = "ID";
            idColumn.Name = "ID";
            idColumn.Visible = false; // скрываем
            dgv.Columns.Add(idColumn);

            // 1. Картинка
            DataGridViewImageColumn imgColumn = new DataGridViewImageColumn();
            //DataGridViewTextBoxColumn imgColumn = new DataGridViewTextBoxColumn();
            imgColumn.HeaderText = "Image";
            imgColumn.Name = "Image";
            imgColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            
            dgv.Columns.Add(imgColumn);

            // 2. Имя
            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.HeaderText = "Name";
            nameColumn.Name = "Name";
            dgv.Columns.Add(nameColumn);

            // 3. Кол-во игроков
            DataGridViewTextBoxColumn playersColumn = new DataGridViewTextBoxColumn();
            playersColumn.HeaderText = "Players";
            playersColumn.Name = "Players";
            dgv.Columns.Add(playersColumn);

            // 4. Страна
            DataGridViewTextBoxColumn countryColumn = new DataGridViewTextBoxColumn();
            countryColumn.HeaderText = "Country";
            countryColumn.Name = "Country";
            dgv.Columns.Add(countryColumn);
        }

        public static void GridInsertTeams(DataGridView dgv, IEnumerable<FootballTeamsEntity> teams)
        {
            GridToTeamFormat(dgv);
            dgv.Rows.Clear();
            foreach (var team in teams)
            {
                dgv.RowTemplate.Height = 100;
                byte[] bytes = Convert.FromBase64String(team.Logo);
                using (var ms = new MemoryStream(bytes))
                {
                    


                    dgv.Rows.Add(
                        team.Id,
                        Image.FromStream(ms),
                        team.Name,
                        team.PlayersCount,
                        team.Land
                    );
                }
            }
        }

        public static void GridInsertPlayers(DataGridView dgv, IEnumerable<FootballPlayerEntity> players)
        {
            GridToPlayerFormat(dgv);
            dgv.Rows.Clear();
            foreach (var player in players)
            {
                dgv.RowTemplate.Height = 75;
                dgv.Rows.Add(
                    player.Id,
                    player.Name,
                    player.Secondname,
                    player.Age,
                    player.Description
                );
            }
        }
    }
}
