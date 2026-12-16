import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../../api/api';
import {
  transactionsCreate,
  transactionsDelete,
  transactionsGet,
  transactionsList,
  transactionsUpdate,
} from '../../api/functions';
import { TransactionRequest, TransactionResponse, TransactionType } from '../../api/models';

export interface TransactionFilters {
  /** yyyy-MM-dd, inclusive */
  from: string;
  /** yyyy-MM-dd, inclusive */
  to: string;
  walletId: number | null;
  categoryId: number | null;
  type: TransactionType | null;
}

export const EMPTY_FILTERS: TransactionFilters = { from: '', to: '', walletId: null, categoryId: null, type: null };

/** State for the transactions feature: filters, paging and the current page of items. */
@Injectable()
export class TransactionsStore {
  private readonly api = inject(Api);

  readonly filters = signal<TransactionFilters>(EMPTY_FILTERS);
  readonly page = signal(1);
  readonly pageSize = signal(20);
  readonly items = signal<TransactionResponse[]>([]);
  readonly total = signal(0);
  readonly loading = signal(false);

  private pageSizeChosen = false;

  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.total() / this.pageSize())));

  async load(): Promise<void> {
    const f = this.filters();
    this.loading.set(true);
    try {
      const result = await this.api.invoke(transactionsList, {
        from: f.from || undefined,
        to: f.to || undefined,
        walletId: f.walletId ?? undefined,
        categoryId: f.categoryId ?? undefined,
        type: f.type ?? undefined,
        page: this.page(),
        pageSize: this.pageSize(),
      });
      this.items.set(result.items);
      this.total.set(result.totalCount);
    } finally {
      this.loading.set(false);
    }
  }

  /** Uses the settings' page size the first time the list opens. */
  useDefaultPageSize(size: number): void {
    if (this.pageSizeChosen) return;
    this.pageSize.set(size);
    this.pageSizeChosen = true;
  }

  setFilters(changes: Partial<TransactionFilters>): Promise<void> {
    this.filters.update((f) => ({ ...f, ...changes }));
    this.page.set(1);
    return this.load();
  }

  resetFilters(): Promise<void> {
    this.filters.set(EMPTY_FILTERS);
    this.page.set(1);
    return this.load();
  }

  goToPage(page: number): Promise<void> {
    this.page.set(Math.min(Math.max(1, page), this.totalPages()));
    return this.load();
  }

  get(id: number): Promise<TransactionResponse> {
    return this.api.invoke(transactionsGet, { id });
  }

  async create(body: TransactionRequest): Promise<void> {
    await this.api.invoke(transactionsCreate, { body });
    await this.load();
  }

  async update(id: number, body: TransactionRequest): Promise<void> {
    await this.api.invoke(transactionsUpdate, { id, body });
    await this.load();
  }

  async remove(id: number): Promise<void> {
    await this.api.invoke(transactionsDelete, { id });
    await this.load();
  }
}
