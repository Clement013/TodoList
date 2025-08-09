import axios, { AxiosInstance, AxiosError, AxiosResponse } from 'axios';
import { ApiError, ApiResponseBase } from '@/types/api.types';

// Create axios instance with base configuration
const createApiInstance = (): AxiosInstance => {
    const instance = axios.create({
        baseURL: import.meta.env.VITE_API_BASE_URL || '/api',
        timeout: 10000,
        headers: {
            'Content-Type': 'application/json',
        },
    });

    // Request interceptor
    instance.interceptors.request.use(
        (config) => {
            console.log(`Making ${config.method?.toUpperCase()} request to:`, config.url);
            return config;
        },
        (error) => {
            return Promise.reject(error);
        }
    );

    // Response interceptor
    instance.interceptors.response.use(
        (response) => {
            return response;
        },
        (error: AxiosError) => {
            const apiError: ApiError = {
                message: error.message || 'An unexpected error occurred',
                status: error.response?.status || 500,
            };

            if (error.response?.data) {
                const responseData = error.response.data as ApiResponseBase<string>;
                if (responseData.message) {
                    apiError.message = responseData.message;
                }
            }

            console.error('API Error:', apiError);
            return Promise.reject(apiError);
        }
    );

    return instance;
};

// Export the configured API instance
export const api = createApiInstance();

// Helper function to handle API responses
export const handleApiResponse = <T>(response: AxiosResponse<T>): T => {
    return response.data;
};

// Helper function to handle API errors
export const handleApiError = (error: unknown): ApiError => {
    const axiosError = error as AxiosError;

    const defaultError: ApiError = {
        message: 'An unexpected error occurred',
        status: 500,
    };

    if (axiosError?.response) {
        const responseData = axiosError.response.data as Partial<ApiResponseBase<string>>;
        return {
            message: responseData?.message || axiosError.message || defaultError.message,
            status: axiosError.response.status,
        };
    }

    return defaultError;
};

//// Helper function to handle API success Messages
//export const handleApiSuccess = <T>(response: ApiResponseBase<T>):  => {
//    response.
//}