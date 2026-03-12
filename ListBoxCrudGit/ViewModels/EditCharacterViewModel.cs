using System.Linq;
using System.Reactive;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using ListBoxCrudGit.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ListBoxCrudGit.ViewModels;

public class EditCharacterViewModel: ViewModelBase
{
    private readonly Character _character;
    
     [Reactive] public string Name { get; set; }
     [Reactive] public string Description { get; set; }
     [Reactive] public string Role { get; set; } 
     
     
     public ReactiveCommand<Unit, Unit> SaveCommand { get; }
     public ReactiveCommand<Unit, Unit> CancelCommand { get; }

     public EditCharacterViewModel(Character character)
     {
         _character = character;
         
         Name = _character.Name;
         Description = _character.Description;
         Role = _character.Role;


         var isValid = this.WhenAnyValue(
             x => x.Name,
             x => x.Description,
             x => x.Role,
             (name, description, role) =>
                 !string.IsNullOrWhiteSpace(name) &&
                 !string.IsNullOrWhiteSpace(description) &&
                 !string.IsNullOrWhiteSpace(role)
         );

         SaveCommand = ReactiveCommand.Create(() =>
         {
             _character.Name = Name.Trim();
             _character.Description = Description.Trim();
             _character.Role = Role.Trim();
             CloseWindow();
         }, isValid);

         CancelCommand = ReactiveCommand.Create(CloseWindow);

     }


     private void CloseWindow()
     {
        App.WindowService!.CloseWindow(this); 
     }
     
     
     
     
     
     
     
     
     
     
     
}