using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Reactive;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia;
using ListBoxCrudGit.Extensions;
using ListBoxCrudGit.Models;
using ListBoxCrudGit.Services;
using ListBoxCrudGit.Views;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ListBoxCrudGit.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
   private const string FilePath = "Data/characters.json";
   
   private readonly IDialogService _dialogService;

   private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
 
   [Reactive] public string NewName { get; set; } = string.Empty;
   [Reactive] public string NewRole { get; set; } = string.Empty;
   [Reactive] public string NewDescription { get; set; } = string.Empty;
   
   public ReactiveCommand<Unit, Unit> AddCommand { get; }
   public  ReactiveCommand<Unit, Unit> SaveCommand { get; }
   public ReactiveCommand<Character, Unit> EditCommand { get; }
   public ReactiveCommand<Character, Unit> DeleteCommand { get; }
  
   public ObservableCollection<Character> Characters { get; } = [];

   public MainWindowViewModel(IDialogService dialogService)
   {
      _dialogService = dialogService;
      
      LoadCharacters();
      AddCommand = ReactiveCommand.Create(AddCharacter);
      SaveCommand = ReactiveCommand.Create(SaveToJson);
      EditCommand = ReactiveCommand.CreateFromTask<Character>(OpenEditWindowAsync);
      DeleteCommand = ReactiveCommand.CreateFromTask<Character>(DeleteCharacterAsync);

   }

   private async Task DeleteCharacterAsync(Character character)
   {
      if (character == null) return;

      var isConfirm = await _dialogService.ShowConfirmationDialogAsync($"Do you want to delete {character.Name}?");

      if (isConfirm)
      {
         Characters.Remove(character);
         SaveToJson();
      }
   }

   private async Task OpenEditWindowAsync(Character character)
   {
      await new EditWindow
      {
         DataContext = new EditCharacterViewModel(character)
      }.ShowDialog(Application.Current!.GetMainWindow()!);
   }

   private void AddCharacter()
   {
      if (new List<string> { NewName, NewRole, NewDescription }.Any(string.IsNullOrWhiteSpace))
      {
         Console.WriteLine("Wszystkie pola muszą być wypełnione");
         return;
      }
      
      Characters.Add(new Character
      {
         Name = NewName, 
         Role = NewRole, 
         Description = NewDescription
      });
      NewName = NewRole = NewDescription = string.Empty;
   }

   private void SaveToJson()
   {
      try
      {
         
         File.WriteAllText(FilePath, JsonSerializer.Serialize(Characters, JsonOptions));
         Console.WriteLine("Udało się zapisać dane do pliku json");
         
      }catch(Exception exception) when(exception is FileNotFoundException or
                                       IOException or 
                                       UnauthorizedAccessException or 
                                       JsonException
                                       )
      {
         Console.WriteLine(exception.Message);
      }catch(Exception exception)
      {
         Console.WriteLine(exception.Message);
      }
   }
   
   private void LoadCharacters()
   {
      Characters.Clear();

      if (!File.Exists(FilePath)) return;
      try
      {
         var jsonData = File.ReadAllText(FilePath);
         var list = JsonSerializer.Deserialize< List<Character> >(jsonData);
         if (list == null) return;
         foreach (var character in list)
         {
            Characters.Add(character);
         }

         foreach (var character in Characters)
         {
            Console.WriteLine(character.Name);
         }
         
      }
      catch (Exception exception)
      {
         Console.WriteLine(exception);
      }
      
   }
}