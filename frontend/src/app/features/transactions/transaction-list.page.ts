import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TransactionResponse, TransactionType } from '../../api/models';
import { CategoriesStore } from '../categories/categories.store';
import { SettingsStore } from '../settings/settings.store';
import { WalletsStore } from '../wallets/wallets.store';
import { TransactionsStore } from './transactions.store';

@Component({
  selector: 'app-transaction-list-page',
  imports: [RouterLink, DatePipe, CurrencyPipe],
  templateUrl: './transaction-list.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: `
    .filters { display: grid; grid-template-columns: repeat(5, 1fr) auto; gap: 1rem; align-items: end; }
    .filters .form-group { margin-bottom: 0; }
    .income { color: var(--success); }
    .expense { color: var(--danger); }
    .nowrap { white-space: nowrap; }
    .actions { display: flex; gap: 0.5rem; justify-content: flex-end; }
    @media (max-width: 900px) { .filters { grid-template-columns: 1fr 1fr; } }
  `,
})
export class TransactionListPage implements OnInit {
  protected readonly store = inject(TransactionsStore);
  protected readonly wallets = inject(WalletsStore);
  protected readonly categories = inject(CategoriesStore);
  private readonly settings = inject(SettingsStore);

  async ngOnInit(): Promise<void> {
    await this.settings.ensureLoaded();
    this.store.useDefaultPageSize(this.settings.defaultPageSize());
    await Promise.all([this.store.load(), this.wallets.load(), this.categories.ensureLoaded()]);
  }

  protected onDate(key: 'from' | 'to', event: Event): void {
    void this.store.setFilters({ [key]: (event.target as HTMLInputElement).value });
  }

  protected onId(key: 'walletId' | 'categoryId', event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    void this.store.setFilters({ [key]: value ? Number(value) : null });
  }

  protected onType(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    void this.store.setFilters({ type: value ? (value as TransactionType) : null });
  }

  /** Positive for income, negative for expense. */
  protected signed(t: TransactionResponse): number {
    return t.type === 'Income' ? t.amount : -t.amount;
  }

  protected currency(t: TransactionResponse): string {
    return this.wallets.byId().get(t.walletId)?.currencyCode ?? 'EUR';
  }

  protected async remove(t: TransactionResponse): Promise<void> {
    if (!confirm(`Delete "${t.title}"? The wallet balance will be updated.`)) return;
    await this.store.remove(t.id);
    await this.wallets.load();
  }
}
