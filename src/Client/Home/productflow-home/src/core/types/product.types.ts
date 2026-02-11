export interface IProduct {
  id: string;  
  name: string;
  description: string;
    slug: string;
  price: number;
  stock: number;
  imageUrl : string;
  categoryName : string;
  createdDate : string;
}
export interface IProductFilter {
  minPrice?: number;
  maxPrice?: number;
  pageSize?: number;
  pageNumber?: number;
  categoryId?: string;
}
export interface IApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
}
