import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../../api/api';
import { categoriesList } from '../../api/functions';
import { CategoryResponse } from '../../api/models';

/** Categories rarely change, so they are loaded once and shared. */
@Injectable({ providedIn: 'root' })
export class CategoriesStore {
  private readonly api = inject(Api);
  private loaded = false;

  readonly categories = signal<CategoryResponse[]>([]);
  readonly byId = computed(() => new Map(this.categories().map((c) => [c.id, c])));

  async ensureLoaded(): Promise<void> {
    if (this.loaded) return;
    this.categories.set(await this.api.invoke(categoriesList));
    this.loaded = true;
  }
}
