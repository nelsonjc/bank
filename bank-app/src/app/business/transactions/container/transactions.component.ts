import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { Transaction } from '../../../core/models/transaction/transaction.model';
import { TransactionService } from '../../../core/services/transaction/transaction.service';
import { NotificationService } from '../../../core/services/notification/notification.service';
import { TransactionFormComponent } from "../components/transaction-form/transaction-form.component";

@Component({
  selector: 'app-transactions',
  imports: [CommonModule, ReactiveFormsModule, FormsModule, TransactionFormComponent],
  templateUrl: './transactions.component.html',
  styleUrl: './transactions.component.scss'
})
export class TransactionsComponent implements OnInit {

  transactions: Transaction[] = [];
  searchText: string = '';
  showTransactionForm: boolean = false;
  idTransactionEdit: string | null = null;

  constructor(
    private transactionService: TransactionService,
    private notificationService: NotificationService
  ) { }

  ngOnInit(): void {
    this.loadTransactions();
  }

  // Filtrar transacciones por texto
  filteredTransactions(): Transaction[] {
    const term = this.searchText.toLowerCase();
    return this.transactions.filter(t =>
      t.account.toLowerCase().includes(term) ||
      t.customer.toLowerCase().includes(term) ||
      t.transactionTypeName.toLowerCase().includes(term)
    );
  }

  // Cargar todas las transacciones
  loadTransactions(): void {
    this.transactionService.getAll().subscribe({
      next: res => {
        if (res?.success && res.data) {
          this.transactions = res.data;
        }
      },
      error: err => {
        this.notificationService.showError('Error cargando transacciones');
      }
    });
  }

  // Abrir formulario para nueva transacción
  openNewTransaction(): void {
    this.idTransactionEdit = null;
    this.showTransactionForm = true;
  }

  // Abrir formulario para editar transacción
  editTransaction(transaction: Transaction): void {
    this.idTransactionEdit = transaction.idTransaction;
    this.showTransactionForm = true;
  }

  // Cerrar modal
  closeTransactionForm(): void {
    this.showTransactionForm = false;
  }

  // Eliminar transacción
  deleteTransaction(transaction: Transaction): void {
    this.notificationService.showConfirm(
      `¿Está seguro de eliminar la transacción de ${transaction.value} del cliente ${transaction.customer}?`
    ).then((result) => {
      if (result) {
        this.transactionService.delete(transaction.idTransaction).subscribe({
          next: res => {
            if (res?.success) {
              this.notificationService.showSuccess('Transacción eliminada correctamente');
              this.loadTransactions();
            } else {
              this.notificationService.showError('Error eliminando la transacción');
            }
          },
          error: err => {
            this.notificationService.showError('Error eliminando la transacción');
          }
        });
      }
    });
  }
}