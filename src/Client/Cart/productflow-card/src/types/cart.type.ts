export interface ICartItem {
  id: string;
  name: string;
  price: number;
  imageUrl?: string;  
  image?: string;    
  quantity: number;   
  slug?: string;
}