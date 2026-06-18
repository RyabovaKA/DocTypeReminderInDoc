using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using Ascon.Pilot.SDK;

namespace DocTypeReminderInDoc
{
    [Export(typeof(IObjectChangeProcessor))]
    public class OutcomingDocumentValidatorHandler : IObjectChangeProcessor
    {
        private static readonly Dictionary<string, int> _warningCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> AllowedValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "cd443ffc-0b11-472e-ba02-f34d37edd21a", // GUID Письмо
            "2599767a-bf59-4915-b97f-f19cec056ba2", // GUID Письмо в период строительства и эксплуатации
            "Письмо",
            "Письмо в период строительства и эксплуатации"
        };

        public bool ProcessChanges(IEnumerable<DataObjectChange> changes, IObjectModifier modifier)
        {
            foreach (var change in changes)
            {
                if (change.Old != null || change.New.Type.Name != "out_doc")
                    continue;

                change.New.Attributes.TryGetValue("code", out var codeValue);
                change.New.Attributes.TryGetValue("vid_doc", out var vidDocValue);

                var codeValues = ExtractValues(codeValue);
                codeValues.Remove("00000000-0000-0000-0000-000000000000");

                if (codeValues.Count > 0)
                {
                    string code = codeValues.First();
                    var selectedValues = ExtractValues(vidDocValue);

                    // СЦЕНАРИЙ 1: Поле ПУСТОЕ (мягкое напоминание на 2 клика)
                    if (selectedValues.Count == 0)
                    {
                        _warningCounts.TryGetValue(code, out int count);

                        if (count == 0)
                        {
                            _warningCounts[code] = 1;
                            ShowWarning("Вы не заполнили поле \"Вид документа\".\n\n" +
                                        "Для объектовых писем используется вид \"Письмо\" или \"Письмо в период строительства и эксплуатации\".");

                            throw new OperationCanceledException("Предупреждение!");
                        }
                        else if (count == 1)
                        {
                            _warningCounts[code] = 2;
                            ShowWarning("Укажите, пожалуйста, поле \"Вид документа\"!\n\n" +
                                        "Для объектовых писем используется вид \"Письмо\" или \"Письмо в период строительства и эксплуатации\".\n\n");

                            throw new OperationCanceledException("Предупреждение!");
                        }
                        else
                        {
                            _warningCounts.Remove(code);
                            return true;
                        }
                    }

                    // СЦЕНАРИЙ 2: В поле ЧТО-ТО ВЫБРАНО
                    else
                    {
                        bool isValid = selectedValues.All(val => AllowedValues.Contains(val));

                        if (!isValid)
                        {
                            ShowWarning("Неверно указан \"Вид документа\".\n\n" +
                                        "Для объектовых писем используется вид \"Письмо\" или \"Письмо в период строительства и эксплуатации\".");

                            throw new OperationCanceledException("Предупреждение!");
                        }

                        bool hasLetter = selectedValues.Any(v => v.Equals("cd443ffc-0b11-472e-ba02-f34d37edd21a", StringComparison.OrdinalIgnoreCase) ||
                                                                 v.Equals("Письмо", StringComparison.OrdinalIgnoreCase));

                        bool hasConstructionLetter = selectedValues.Any(v => v.Equals("2599767a-bf59-4915-b97f-f19cec056ba2", StringComparison.OrdinalIgnoreCase) ||
                                                                         v.Equals("Письмо в период строительства и эксплуатации", StringComparison.OrdinalIgnoreCase));

                        if (hasLetter && hasConstructionLetter)
                        {
                            ShowWarning("Неверно указан \"Вид документа\".\n\n" +
                                        "Для объектовых писем используется вид \"Письмо\" или \"Письмо в период строительства\".");

                            throw new OperationCanceledException("Предупреждение!");
                        }

                        _warningCounts.Remove(code);
                    }
                }
                else
                {
                    _warningCounts.Remove("");
                }
            }

            return true;
        }

        private static HashSet<string> ExtractValues(object rawValue)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (rawValue == null)
                return result;

            if (rawValue is System.Collections.IEnumerable enumerable && !(rawValue is string))
            {
                foreach (var item in enumerable)
                {
                    if (item != null)
                    {
                        string val = item.ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(val))
                            result.Add(val);
                    }
                }
            }
            else
            {
                string val = rawValue.ToString().Trim();
                if (!string.IsNullOrWhiteSpace(val))
                    result.Add(val);
            }

            return result;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Предупреждение",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}