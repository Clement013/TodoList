// Base API Response structure matching your backend
export interface ApiResponseBase<T> {
    data: T | null;
    message: string;
    status: ApiResponseBaseStatus;
}

export enum ApiResponseBaseStatus {
    Success = 1,
    Failed,
    Error
}

// API Error response
export interface ApiError {
    message: string;
    status: number;
}

// Generic API response wrapper
export type ApiResponse<T> = ApiResponseBase<T>;

// Loading states
export interface LoadingState {
    isLoading: boolean;
    error: string | null;
}

// Success response type
export interface ApiSuccessMessage {
    isSuccess: boolean;
    message: string;
    key: string;
}