import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormField, form, maxLength, min, pattern, required, submit } from '@angular/forms/signals';
import { TransactionRequest, TransactionResponse, TransactionType } from '../../api/models';
import { CategoriesStore } from '../categories/categories.store';
import { WalletsStore } from '../wallets/wallets.store';
import { TransactionsStore } from './transactions.store';

/** Form model. Selects hold ids as strings; they are converted on submit. */
interface TransactionFormModel {
  title: string;
  amount: number | null;
  type: TransactionType;
  /** yyyy-MM-dd */
  date: string;
  walletId: string;
  categoryId: string;
  nif: string;
  notes: string;
}

const today = (): string => new Date().toISOString().slice(0, 10);

@Component({
  selector: 'app-transaction-form-page',
  imports: [FormField, RouterLink],
  templateUrl: './transaction-form.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TransactionFormPage implements OnInit {
  private readonly store = inject(TransactionsStore);
  private readonly router = inject(Router);
  protected readonly wallets = inject(WalletsStore);
  protected readonly categories = inject(CategoriesStore);

  /** Route parameter (component input binding); missing when creating. */
  readonly id = input<string>();
  protected readonly isEdit = computed(() => !!this.id());
  protected readonly loaded = signal(false);

  protected readonly model = signal<TransactionFormModel>({
    title: '',
    amount: null,
    type: 'Expense',
    date: today(),
    walletId: '',
    categoryId: '',
    nif: '',
    notes: '',
  });

  protected readonly transactionForm = form(this.model, (p) => {
    required(p.title, { message: 'Title is required.' });
    maxLength(p.title, 200, { message: 'At most 200 characters.' });
    required(p.amount, { message: 'Amount is required.' });
    min(p.amount, 0.01, { message: 'Amount must be greater than zero.' });
    required(p.date, { message: 'Date is required.' });
    required(p.walletId, { message: 'Pick a wallet.' });
    required(p.categoryId, { message: 'Pick a category.' });
    pattern(p.nif, /^(\d{9})?$/, { message: 'NIF must be exactly 9 digits.' });
    maxLength(p.nif, 9);
    maxLength(p.notes, 1000, { message: 'At most 1000 characters.' });
  });

  /** Categories that fit the selected type. */
  protected readonly categoryOptions = computed(() => {
    const type = this.model().type;
    const selected = this.model().categoryId;
    return this.categories.categories().filter((c) => c.kind === 'Both' || c.kind === type || String(c.id) === selected);
  });

  async ngOnInit(): Promise<void> {
    await Promise.all([this.wallets.load(), this.categories.ensureLoaded()]);

    const id = this.id();
    if (id) {
      this.model.set(this.toModel(await this.store.get(Number(id))));
    } else if (this.wallets.wallets().length === 1) {
      this.model.update((m) => ({ ...m, walletId: String(this.wallets.wallets()[0].id) }));
    }
    this.loaded.set(true);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    await submit(this.transactionForm, async () => {
      const body = this.toRequest(this.model());
      const id = this.id();
      try {
        if (id) {
          await this.store.update(Number(id), body);
        } else {
          await this.store.create(body);
        }
      } catch {
        return undefined; // the error interceptor already showed the message
      }
      await this.router.navigate(['/transactions']);
      return undefined;
    });
  }

  private toModel(t: TransactionResponse): TransactionFormModel {
    return {
      title: t.title,
      amount: t.amount,
      type: t.type,
      date: t.date.slice(0, 10),
      walletId: String(t.walletId),
      categoryId: String(t.categoryId),
      nif: t.nif ?? '',
      notes: t.notes ?? '',
    };
  }

  private toRequest(m: TransactionFormModel): TransactionRequest {
    return {
      title: m.title.trim(),
      amount: m.amount ?? 0,
      type: m.type,
      date: `${m.date}T00:00:00Z`,
      walletId: Number(m.walletId),
      categoryId: Number(m.categoryId),
      nif: m.nif.trim() || null,
      notes: m.notes.trim() || null,
    };
  }
}
