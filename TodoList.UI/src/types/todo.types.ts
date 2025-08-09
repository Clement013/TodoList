// Todo entity (matches your backend TodoListResp)
export interface Todo {
    id: number;
    title: string;
    description: string;
    isCompleted: boolean;
    createdAt: string;
    updatedAt: string;
}

// Create Todo request (matches your backend CreateTodoReq)
export interface CreateTodoRequest {
    title: string;
    description: string;
    isCompleted: boolean;
}

// Update Todo request (matches your backend UpdateTodoReq)
export interface UpdateTodoRequest {
    id: number;
    title: string;
    description: string;
    isCompleted: boolean;
}

// Created Todo response (matches your backend CreatedTodoResp)
export interface CreatedTodoResponse {
    id: number;
    title: string;
    description: string;
    isCompleted: boolean;
    updatedAt: string;
}

// Form data for Todo operations
export interface TodoFormData {
    title: string;
    description: string;
    isCompleted: boolean;
}

// Todo filters/search
export interface TodoFilters {
    showCompleted: boolean;
    showPending: boolean;
    searchTerm: string;
}