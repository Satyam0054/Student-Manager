import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'sort',
  pure: false // Allows the pipe to re-run when the array data changes
})
export class SortPipe implements PipeTransform {

  transform(list: any[], sortKey: string, sortDir: string): any[] {
    // 1. Guard Clause: If data is empty or no key selected, do nothing
    if (!list || !sortKey) {
      return list;
    }

    // 2. Sort the list
    return list.sort((a, b) => {
      // Get the values we want to compare (e.g., student.Name)
      let valueA = a[sortKey];
      let valueB = b[sortKey];

      // Handle Strings: Convert to lowercase for fair comparison
      // (So "Alice" and "alice" are treated as the same letter)
      if (typeof valueA === 'string') {
        valueA = valueA.toLowerCase();
      }
      if (typeof valueB === 'string') {
        valueB = valueB.toLowerCase();
      }

      // 3. Comparison Logic
      let comparison = 0;
      if (valueA < valueB) {
        comparison = -1;
      } else if (valueA > valueB) {
        comparison = 1;
      }

      // 4. Handle Direction (Flip result if Descending)
      return sortDir === 'asc' ? comparison : -comparison;
    });
  }
}