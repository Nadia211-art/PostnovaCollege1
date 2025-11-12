using PostnovaCollege1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PostnovaCollege1.Pages
{
    /// <summary>
    /// Логика взаимодействия для JournalPage.xaml
    /// </summary>
    public partial class JournalPage : Page
    {
        public JournalPage()
        {
            InitializeComponent();

            SpecialCmb.SelectedValue = "Id";
            SpecialCmb.DisplayMemberPath = "Name";
            SpecialCmb.ItemsSource=App.context.Special.ToList();

            DirectionCmb.SelectedValue = "Id";
            DirectionCmb.DisplayMemberPath = "Name";
            DirectionCmb.ItemsSource = App.context.Direction.ToList();

            ActivityCmb.SelectedValue = "Id";
            ActivityCmb.DisplayMemberPath = "Name";
            ActivityCmb.ItemsSource = App.context.Activity.ToList();

            GroupCmb.SelectedValue = "Id";
            GroupCmb.DisplayMemberPath = "Name";
            GroupCmb.ItemsSource = App.context.Group.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(SpecialCmb.Text) && string.IsNullOrEmpty(DirectionCmb.Text) && string.IsNullOrEmpty(ActivityCmb.Text) && string.IsNullOrEmpty(GroupCmb.Text)&& string.IsNullOrEmpty(MarkTb.Text))
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                Journal journal = new Journal()
                {
                    Mark = Convert.ToDecimal(MarkTb.Text),
                    Activity = ActivityCmb.SelectedItem as Activity,
                    Group = GroupCmb.SelectedItem as Group,
                    DateEvent=(DateTime)DateEventDp.SelectedDate

                };

                App.context.Journal.Add(journal);
                App.context.SaveChanges();
                MessageBox.Show("Журнал добавлен");

                MarkTb.Text = "";
                SpecialCmb.Text = "";
                DirectionCmb.Text = "";
                GroupCmb.Text = "";
                ActivityCmb.Text = "";
                DateEventDp.Text = "";
            }
        }
    }
}
