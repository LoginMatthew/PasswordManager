using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PasswordManager.Constants
{
    class AppTheme
    {
        /*

         <ResourceDictionary Source = "/Styles/UIColors.xaml" />
                < ResourceDictionary Source="/Styles/ControlStyles.xaml"/>
                <ResourceDictionary Source = "/CustomControls/ModalControl/Themes/ModalControlGeneric.xaml" />
                < ResourceDictionary Source="/CustomControls/LoadingSpinnerControl/Themes/LoadingSpinnerControlGeneric.xaml"/>
                <ResourceDictionary Source = "/CustomControls/DropdownMenuControl/Themes/DropdownMenuControlGeneric.xaml" />*/
        public static void ChangeToThemeBlue()
        {
            List<ResourceDictionary> themes = new List<ResourceDictionary>();
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/UIColors.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ThemeBlue.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ControlStyles.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/ModalControl/Themes/ModalControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/LoadingSpinnerControl/Themes/LoadingSpinnerControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/DropdownMenuControl/Themes/DropdownMenuControlGeneric.xaml", UriKind.Relative) });

            App.Current.Resources.Clear();
            foreach (var theme in themes)
            {
                App.Current.Resources.MergedDictionaries.Add(theme);
            }
        }

        public static void ChangeToThemeOrange()
        {
            List<ResourceDictionary> themes = new List<ResourceDictionary>();
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/UIColors.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ThemeOrange.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ControlStyles.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/ModalControl/Themes/ModalControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/LoadingSpinnerControl/Themes/LoadingSpinnerControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/DropdownMenuControl/Themes/DropdownMenuControlGeneric.xaml", UriKind.Relative) });

            App.Current.Resources.Clear();
            foreach (var theme in themes)
            {
                App.Current.Resources.MergedDictionaries.Add(theme);
            }
        }


        public static void ChangeToThemePurple()
        {
            List<ResourceDictionary> themes = new List<ResourceDictionary>();
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/UIColors.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ThemePurple.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ControlStyles.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/ModalControl/Themes/ModalControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/LoadingSpinnerControl/Themes/LoadingSpinnerControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/DropdownMenuControl/Themes/DropdownMenuControlGeneric.xaml", UriKind.Relative) });

            App.Current.Resources.Clear();
            foreach (var theme in themes)
            {
                App.Current.Resources.MergedDictionaries.Add(theme);
            }
        }

        public static void ChangeToThemeGreen()
        {
            List<ResourceDictionary> themes = new List<ResourceDictionary>();
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/UIColors.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ThemeGreen.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("Styles/ControlStyles.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/ModalControl/Themes/ModalControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/LoadingSpinnerControl/Themes/LoadingSpinnerControlGeneric.xaml", UriKind.Relative) });
            themes.Add(new ResourceDictionary() { Source = new Uri("CustomControls/DropdownMenuControl/Themes/DropdownMenuControlGeneric.xaml", UriKind.Relative) });

            App.Current.Resources.Clear();
            foreach (var theme in themes)
            {
                App.Current.Resources.MergedDictionaries.Add(theme);
            }
        }
    }
}
