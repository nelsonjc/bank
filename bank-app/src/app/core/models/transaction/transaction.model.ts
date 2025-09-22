export interface Transaction {
  idTransaction: string;
  transactionType: number;
  transactionTypeName: string;
  value: number;
  balance: number;
  idAccount: string;
  account: string;
  idCustomer: string;
  customer: string;
  createdAt: string;
  updatedAt?: string;
}

export const TRANSACTION_TYPE = {
  deposito: { id: 1, name: 'Depósito' },
  retiro: { id: 2, name: 'Retiro' },
  list: [
    { id: 1, name: 'Depósito' },
    { id: 2, name: 'Retiro' },
  ]
};
