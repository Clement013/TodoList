import { api, handleApiResponse } from './api';
import {
    Todo,
    CreateTodoRequest,
    UpdateTodoRequest,
    CreatedTodoResponse
} from '@/types/todo.types';
import { ApiResponse } from '@/types/api.types';

export class TodoService {
    private readonly basePath = '/TodoList';

    // Get all todos
    async getAllTodos(): Promise<ApiResponse<Todo[]>> {
        const response = await api.get(`${this.basePath}/GetAllTodos`);
        return handleApiResponse<ApiResponse<Todo[]>>(response);
    }

    // Get todo by id
    async getTodoById(id: number): Promise<ApiResponse<Todo>> {
        const response = await api.get(`${this.basePath}/GetTodoById/${id}`);
        return handleApiResponse<ApiResponse<Todo>>(response);
    }

    // Create new todo
    async createTodo(todoData: CreateTodoRequest): Promise<ApiResponse<CreatedTodoResponse>> {
        const response = await api.post(`${this.basePath}/CreateTodo`, todoData);
        return handleApiResponse<ApiResponse<CreatedTodoResponse>>(response);
    }

    // Update existing todo
    async updateTodo(todoData: UpdateTodoRequest): Promise<ApiResponse<string>> {
        const response = await api.put(`${this.basePath}/UpdateTodo`, todoData);
        return handleApiResponse<ApiResponse<string>>(response);
    }

    // Delete todo
    async deleteTodo(id: number): Promise<ApiResponse<string>> {
        const response = await api.delete(`${this.basePath}/DeleteTodo/${id}`);
        return handleApiResponse<ApiResponse<string>>(response);
    }
}

// Export singleton instance
export const todoService = new TodoService();