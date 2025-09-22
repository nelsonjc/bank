export interface TransactionUpdateRequest {
  idTransaction: string;
  idAccount: string;
  transactionType: number;       
  value: number;
}