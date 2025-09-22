export interface AccountUpdateRequest {
  idAccount: string;
  number: string;
  accountType: number;       
  openingBalance: number;
  state: boolean;
  idCustomer: string;   
}