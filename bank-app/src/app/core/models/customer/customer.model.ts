export interface Customer {
  idCustomer: string
  name: string;
  gender: number;
  genderName: string;
  age: number;
  identificationNumber: string;
  address: string;
  phoneNumber: string;
  state: boolean;
  createdAt: string;
  updateAt?: string;
}

export const GENDERS = {
  masculino: { id: 1, name: 'Masculino' },
  femenino: { id: 2, name: 'Femenino' },
  otro: { id: 3, name: 'Otro' },
  list: [
    { id: 1, name: 'Masculino' },
    { id: 2, name: 'Femenino' },
    { id: 3, name: 'Otro' },
  ]
};
