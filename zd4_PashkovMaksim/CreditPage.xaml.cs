using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4_PashkovMaksim
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CreditPage :ContentPage
    {
        public CreditPage ()
        {
            InitializeComponent( );
        }

        private void rateSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            rateLabel.Text =
                $"{Math.Round(rateSlider.Value)} %";
        }
       

        private void Button_Clicked (
            object sender,
            EventArgs e)
        {
            double sum =
                Convert.ToDouble(sumEntry.Text);

            int months =
                Convert.ToInt32(monthEntry.Text);

            double annualRate =
                rateSlider.Value;

            double monthlyRate =
                annualRate / 100 / 12;

            double payment =
                sum *
                (monthlyRate *
                Math.Pow(1 + monthlyRate, months))
                /
                (Math.Pow(1 + monthlyRate, months) - 1);

            double total =
                payment * months;

            double overpay =
                total - sum;

            monthPayLabel.Text =
                $"Ежемесячный платеж: {payment:F2}";

            totalLabel.Text =
                $"Общая сумма: {total:F2}";

            overpayLabel.Text =
                $"Переплата: {overpay:F2}";
        }
    }
}