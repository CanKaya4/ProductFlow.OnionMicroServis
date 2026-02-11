export interface IProduct {
  id: string;  
  name: string;
  description: string;
  price: number;
  stock: number;
  imageUrl : string;
  categoryName : string;
  createdDate : string;
}

export interface IApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
}