export interface Account {
  idAccount: string;       
  number: string;
  type: number;       
  typeName: string;
  balance: number;        
  state: boolean;
  idCustomer: string;      
  customer: string;
  createdAt: string;      
  updatedAt?: string;      
}

export const ACCOUNT_TYPE = {
  Ahorros: { id: 1, name: 'Ahorros' },
  Corriente: { id: 2, name: 'Corriente' },
  list: [
    { id: 1, name: 'Ahorros' },
    { id: 2, name: 'Corriente' },
  ]
};
