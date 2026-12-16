import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CategoryKind, CategoryResponse } from '../../api/models';
import { CategoriesStore } from './categories.store';

@Component({
  selector: 'app-category-list-page',
  imports: [RouterLink],
  templateUrl: './category-list.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: `
    .swatch { display: inline-block; width: 0.9rem; height: 0.9rem; border-radius: 50%; vertical-align: middle; border: 1px solid var(--border); }
    .actions { display: flex; gap: 0.5rem; justify-content: flex-end; }
  `,
})
export class CategoryListPage implements OnInit {
  protected readonly store = inject(CategoriesStore);

  ngOnInit(): Promise<void> {
    return this.store.load();
  }

  protected badge(kind: CategoryKind): string {
    return kind === 'Income' ? 'badge-success' : kind === 'Expense' ? 'badge-danger' : 'badge-purple';
  }

  protected async remove(c: CategoryResponse): Promise<void> {
    if (!confirm(`Delete category "${c.name}"?`)) return;
    try {
      await this.store.remove(c.id);
    } catch {
      // a 409 (category in use) is shown by the error interceptor
    }
  }
}
