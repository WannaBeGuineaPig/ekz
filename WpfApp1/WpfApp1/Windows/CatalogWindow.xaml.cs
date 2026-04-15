using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp1.Models;

namespace WpfApp1.Windows
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        User? SignInUser;
        List<string> filterData;
        public CatalogWindow(User? user)
        {
            InitializeComponent();
            SignInUser = user;
            SetData();
        }

        void SetData()
        {
            itemsLV.ItemsSource = EkzContext.Context.Items
                .Include(o => o.IdCategoryNavigation)
                .Include(o => o.IdTypeItemNavigation)
                .Include(o => o.IdManafacturerNavigation)
                .Include(o => o.IdSupplierNavigation)
                .Include(o => o.IdUnitOfMeasuremntNavigation)
                .ToList();
            filterData = EkzContext.Context.ItemSuppliers.Select(o => o.Supplier).ToList();
            filterData.Insert(0, "Все поставщики");
            filterCB.ItemsSource = filterData;
            if (SignInUser == null)
            {
                FIORoleUserTbl.Text = "Гость";
                return;
            }
            FIORoleUserTbl.Text = $"{SignInUser.LastName} {SignInUser.FirstName} {SignInUser.MidleName}\n{EkzContext.Context.Roles.First(obj => obj.Id == SignInUser.IdRole).Role1}";
        }

        void UpdateData(string find = "", int sort = 0, string filter = "Все поставщики")
        {
            var lst = EkzContext.Context.Items
                .Include(o => o.IdCategoryNavigation)
                .Include(o => o.IdTypeItemNavigation)
                .Include(o => o.IdManafacturerNavigation)
                .Include(o => o.IdSupplierNavigation)
                .Include(o => o.IdUnitOfMeasuremntNavigation)
                .ToList();

            if (find.Length > 0)
            {
                lst = lst.Where(o => Regex.IsMatch(o.Articul.ToLower(), find.ToLower()) || Regex.IsMatch(o.IdCategoryNavigation.Category.ToLower(), find.ToLower())
                || Regex.IsMatch(o.IdManafacturerNavigation.Manafacturer.ToLower(), find.ToLower()) || Regex.IsMatch(o.IdSupplierNavigation.Supplier.ToLower(), find.ToLower())
                || Regex.IsMatch(o.IdTypeItemNavigation.Type.ToLower(), find.ToLower()) || Regex.IsMatch(o.IdUnitOfMeasuremntNavigation.UnitOfMeasure.ToLower(), find.ToLower())
                || Regex.IsMatch(o.Description.ToLower(), find.ToLower())
                )
                .ToList();
            }

            if (sort == 0)
            {
                lst = lst.OrderBy(o => o.AmountInStorage).ToList();
            }
            else
            {
                lst = lst.OrderByDescending(o => o.AmountInStorage).ToList();
            }

            if (filter != "Все поставщики")
            {
                lst = lst.Where(o => o.IdSupplierNavigation.Supplier.ToLower() == filter.ToLower()).ToList();
            }

            itemsLV.ItemsSource = lst;
        }

        private void exitBTN_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            this.Close();
        }

        private void orderBTN_Click(object sender, RoutedEventArgs e)
        {

        }

        private void findTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sortCB == null || filterCB == null)
                return;
            TextBox textBox = (TextBox)sender;
            UpdateData(textBox.Text, sortCB.SelectedIndex, filterCB.Text);
        }

        private void sortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (findTB == null || filterCB == null)
                return;
            ComboBox comboBox = (ComboBox)sender;
            UpdateData(findTB.Text, comboBox.SelectedIndex, filterCB.Text);
        }

        private void filterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (findTB == null || sortCB == null)
                return;
            ComboBox comboBox = (ComboBox)sender;
            UpdateData(findTB.Text, sortCB.SelectedIndex, filterData[comboBox.SelectedIndex]);
        }
    }
}
