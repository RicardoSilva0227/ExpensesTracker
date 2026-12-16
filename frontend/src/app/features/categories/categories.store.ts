import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../../api/api';
import { categoriesCreate, categoriesDelete, categoriesList, categoriesUpdate } from '../../api/functions';
import { CategoryRequest, CategoryResponse } from '../../api/models';

/** Categories, shared by the categories, transactions and dashboard features. */
@Injectable({ providedIn: 'root' })
export class CategoriesStore {
  private readonly api = inject(Api);
  private loaded = false;

  readonly categories = signal<CategoryResponse[]>([]);
  readonly byId = computed(() => new Map(this.categories().map((c) => [c.id, c])));

  async ensureLoaded(): Promise<void> {
    if (!this.loaded) await this.load();
  }

  async load(): Promise<void> {
    this.categories.set(await this.api.invoke(categoriesList));
    this.loaded = true;
  }

  async create(body: CategoryRequest): Promise<void> {
    await this.api.invoke(categoriesCreate, { body });
    await this.load();
  }

  async update(id: number, body: CategoryRequest): Promise<void> {
    await this.api.invoke(categoriesUpdate, { id, body });
    await this.load();
  }

  async remove(id: number): Promise<void> {
    await this.api.invoke(categoriesDelete, { id });
    await this.load();
  }
}
