import { IRegisterRequest } from "../types/auth.types";
import { IApiResponse } from "../types/product.types";
import { apiFetch } from "../api/apiClient";


export const AuthService = {
  
  register: async (data: IRegisterRequest): Promise<IApiResponse<any>> => {
    const response = await apiFetch("/Auth/register", {
      method: "POST",
      body: JSON.stringify(data),
    });

    if (!response.ok) {
      const errorResult = await response.json();
      throw new Error(errorResult.message || "Kayıt işlemi sırasında bir hata oluştu.");
    }

    return await response.json();
  },
};