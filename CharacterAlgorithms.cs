using System;
using System.Collections.Generic;

namespace CET2007_Assignment1_Abel
{
    public enum SortField
    {
        Id,
        Name,
        Health,
        Attack,
        Defence
    }

    /// <summary>
    /// Manual implementations of sorting and searching algorithms on character collections.
    /// </summary>
    public static class CharacterAlgorithms
    {
        /// <summary>
        /// Linear search by character ID (works on unsorted lists). Returns matching Character or null.
        /// </summary>
        public static Character LinearSearchById(IList<Character> characters, int id)
        {
            if (characters == null)
                throw new ArgumentNullException(nameof(characters));

            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i] != null && characters[i].Id == id)
                    return characters[i];
            }

            return null;
        }

        /// <summary>
        /// Linear search by partial or full character name (case-insensitive).
        /// </summary>
        public static List<Character> LinearSearchByName(IList<Character> characters, string nameQuery)
        {
            if (characters == null)
                throw new ArgumentNullException(nameof(characters));

            var matches = new List<Character>();
            if (string.IsNullOrWhiteSpace(nameQuery))
                return matches;

            string query = nameQuery.Trim().ToLowerInvariant();
            for (int i = 0; i < characters.Count; i++)
            {
                Character c = characters[i];
                if (c != null && c.Name.ToLowerInvariant().Contains(query))
                    matches.Add(c);
            }

            return matches;
        }

        /// <summary>
        /// Binary search by ID on a list already sorted ascending by ID.
        /// Returns matching Character or null if not found.
        /// </summary>
        public static Character BinarySearchByIdSorted(IList<Character> sortedById, int targetId)
        {
            if (sortedById == null)
                throw new ArgumentNullException(nameof(sortedById));

            int left = 0;
            int right = sortedById.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int midId = sortedById[mid].Id;

                if (midId == targetId)
                    return sortedById[mid];
                if (midId < targetId)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return null;
        }

        /// <summary>
        /// Manual Bubble Sort returning a new sorted list without mutating the original list.
        /// </summary>
        public static List<Character> BubbleSort(IList<Character> source, SortField field, bool descending = false)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var list = new List<Character>(source);
            int n = list.Count;

            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    int cmp = CompareCharacters(list[j], list[j + 1], field);
                    if (descending) cmp = -cmp;

                    if (cmp > 0)
                    {
                        Character temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }

            return list;
        }

        /// <summary>
        /// Manual Selection Sort returning a new sorted list without mutating the original list.
        /// </summary>
        public static List<Character> SelectionSort(IList<Character> source, SortField field, bool descending = false)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var list = new List<Character>(source);
            int n = list.Count;

            for (int i = 0; i < n - 1; i++)
            {
                int selectedIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    int cmp = CompareCharacters(list[j], list[selectedIndex], field);
                    if (descending) cmp = -cmp;

                    if (cmp < 0)
                        selectedIndex = j;
                }

                if (selectedIndex != i)
                {
                    Character temp = list[i];
                    list[i] = list[selectedIndex];
                    list[selectedIndex] = temp;
                }
            }

            return list;
        }

        private static int CompareCharacters(Character a, Character b, SortField field)
        {
            switch (field)
            {
                case SortField.Id:
                    return a.Id.CompareTo(b.Id);
                case SortField.Name:
                    return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                case SortField.Health:
                    return a.MaxHealth.CompareTo(b.MaxHealth);
                case SortField.Attack:
                    return a.Attack.CompareTo(b.Attack);
                case SortField.Defence:
                    return a.Defence.CompareTo(b.Defence);
                default:
                    throw new ArgumentOutOfRangeException(nameof(field));
            }
        }
    }
}
