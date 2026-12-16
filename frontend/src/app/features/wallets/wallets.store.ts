import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../../api/api';
import { walletsCreate, walletsDelete, walletsList, walletsUpdate } from '../../api/functions';
import { CreateWalletRequest, UpdateWalletRequest, WalletResponse } from '../../api/models';

/** Wallets and their balances. Shared with the transactions feature for its selects. */
@Injectable({ providedIn: 'root' })
export class WalletsStore {
  private readonly api = inject(Api);

  readonly wallets = signal<WalletResponse[]>([]);
  readonly loading = signal(false);
  readonly byId = computed(() => new Map(this.wallets().map((w) => [w.id, w])));

  async load(): Promise<void> {
    this.loading.set(true);
    try {
      this.wallets.set(await this.api.invoke(walletsList));
    } finally {
      this.loading.set(false);
    }
  }

  async create(body: CreateWalletRequest): Promise<void> {
    await this.api.invoke(walletsCreate, { body });
    await this.load();
  }

  async update(id: number, body: UpdateWalletRequest): Promise<void> {
    await this.api.invoke(walletsUpdate, { id, body });
    await this.load();
  }

  async remove(id: number): Promise<void> {
    await this.api.invoke(walletsDelete, { id });
    await this.load();
  }
}
