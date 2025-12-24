using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemaProjectt.Views;

public partial class AddActorView : UserControl
{
    private Button? _birthButton;
    private Calendar? _birthCalendar;

    public AddActorView()
    {
        InitializeComponent();

        _birthButton = this.FindControl<Button>("BirthButton");
        _birthCalendar = this.FindControl<Calendar>("BirthCalendar");

        if (_birthCalendar != null)
            _birthCalendar.PropertyChanged += BirthCalendarOnPropertyChanged;
    }

    private void BirthCalendarOnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != Calendar.SelectedDateProperty)
            return;

        if (e.NewValue is DateTime)
        {
            // Flyout сидит на кнопке, вот его и закрываем
            _birthButton?.Flyout?.Hide();
        }
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}