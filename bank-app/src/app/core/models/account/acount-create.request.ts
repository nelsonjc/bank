export interface AccountCreateRequest {
  number: string;
  accountType: number;       
  openingBalance: number;
  state: boolean;
  idCustomer: string;   
}