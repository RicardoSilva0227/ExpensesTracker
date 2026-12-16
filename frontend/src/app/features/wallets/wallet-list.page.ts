import { ChangeDetectionStrategy, Component, OnInit, computed, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { WalletResponse } from '../../api/models';
import { WalletsStore } from './wallets.store';

@Component({
  selector: 'app-wallet-list-page',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './wallet-list.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: `
    .actions { display: flex; gap: 0.5rem; justify-content: flex-end; }
    .negative { color: var(--danger); }
  `,
})
export class WalletListPage implements OnInit {
  protected readonly store = inject(WalletsStore);

  /** Totals per currency, since wallets in different currencies can't be added up. */
  protected readonly totals = computed(() => {
    const totals = new Map<string, number>();
    for (const w of this.store.wallets()) totals.set(w.currencyCode, (totals.get(w.currencyCode) ?? 0) + w.balance);
    return [...totals.entries()].map(([currencyCode, balance]) => ({ currencyCode, balance }));
  });

  ngOnInit(): Promise<void> {
    return this.store.load();
  }

  protected async remove(w: WalletResponse): Promise<void> {
    if (!confirm(`Delete wallet "${w.name}"?`)) return;
    await this.store.remove(w.id);
  }
}
