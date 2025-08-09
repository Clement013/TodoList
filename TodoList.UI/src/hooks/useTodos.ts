import { useState, useEffect, useCallback } from 'react';
import { todoService } from '@/services/todoService';
import { useApi } from './useApi';
import {
    Todo,
    CreateTodoRequest,
    UpdateTodoRequest,
    TodoFilters
} from '@/types/todo.types';
import { ApiResponseBaseStatus, ApiSuccessMessage } from '@/types/api.types';

export function useTodos() {
    const [todos, setTodos] = useState<Todo[]>([]);
    const [filters, setFilters] = useState<TodoFilters>({
        showCompleted: true,
        showPending: true,
        searchTerm: '',
    });
    const [successAlert, setSuccessAlert] = useState<ApiSuccessMessage>({
        message: '',
        isSuccess: false,
        key: ''
    });

    const showSuccessAlert = (message: string) => {
        setSuccessAlert({
            isSuccess: true,
            message,
            key: crypto.randomUUID(), // only when alert is new
        });
    };

    const {
        isLoading: isLoadingTodos,
        error: todosError,
        execute: executeTodos,
        clearError: clearTodosError,
    } = useApi();

    const {
        isLoading: isSubmitting,
        error: submitError,
        execute: executeSubmit,
        clearError: clearSubmitError,
    } = useApi();

    // Fetch all todos
    const fetchTodos = useCallback(async () => {
        const result = await executeTodos(() => todoService.getAllTodos());
        if (result && result.status === ApiResponseBaseStatus.Success) {
            setTodos(result.data || []);
        }
    }, [executeTodos]);

    // Create new todo
    const createTodo = useCallback(async (todoData: CreateTodoRequest): Promise<boolean> => {
        const result = await executeSubmit(() => todoService.createTodo(todoData));
        if (result && result.status === ApiResponseBaseStatus.Success) {
            await fetchTodos(); // Refresh the list
            showSuccessAlert(result.message);
            return true;
        }
        return false;
    }, [executeSubmit, fetchTodos]);

    // Update existing todo
    const updateTodo = useCallback(async (todoData: UpdateTodoRequest): Promise<boolean> => {
        const result = await executeSubmit(() => todoService.updateTodo(todoData));
        if (result && result.status === ApiResponseBaseStatus.Success) {
            await fetchTodos(); // Refresh the list
            showSuccessAlert(result.message);
            return true;
        }
        return false;
    }, [executeSubmit, fetchTodos]);

    // Delete todo
    const deleteTodo = useCallback(async (id: number): Promise<boolean> => {
        const result = await executeSubmit(() => todoService.deleteTodo(id));
        if (result && result.status === ApiResponseBaseStatus.Success) {
            await fetchTodos(); // Refresh the list
            showSuccessAlert(result.message);
            return true;
        }
        return false;
    }, [executeSubmit, fetchTodos]);

    // Toggle todo completion
    const toggleTodoCompletion = useCallback(async (todo: Todo): Promise<boolean> => {
        return await updateTodo({
            id: todo.id,
            title: todo.title,
            description: todo.description,
            isCompleted: !todo.isCompleted,
        });
    }, [updateTodo]);

    // Filter todos based on current filters
    const filteredTodos = todos.filter(todo => {
        // Filter by completion status
        if (!filters.showCompleted && todo.isCompleted) return false;
        if (!filters.showPending && !todo.isCompleted) return false;

        // Filter by search term
        if (filters.searchTerm) {
            const searchLower = filters.searchTerm.toLowerCase();
            return (
                todo.title.toLowerCase().includes(searchLower) ||
                todo.description.toLowerCase().includes(searchLower)
            );
        }

        return true;
    });

    // Update filters
    const updateFilters = useCallback((newFilters: Partial<TodoFilters>) => {
        setFilters(prev => ({ ...prev, ...newFilters }));
    }, []);


    // Clear success alert
    const clearSuccessAlert = useCallback(() => {
        setSuccessAlert({ message: '', isSuccess: false, key: '' });
    }, []);


    // Clear all errors and success alerts
    const clearAllAlertMessage = useCallback(() => {
        clearTodosError();
        clearSubmitError();
        clearSuccessAlert()
    }, [clearTodosError, clearSubmitError, clearSuccessAlert]);


    // Load todos on mount
    useEffect(() => {
        fetchTodos();
    }, [fetchTodos]);

    // Computed values
    const totalTodos = todos.length;
    const completedTodos = todos.filter(todo => todo.isCompleted).length;
    const pendingTodos = totalTodos - completedTodos;

    return {
        // Data
        todos: filteredTodos,
        allTodos: todos,
        filters,

        // Loading states
        isLoadingTodos,
        isSubmitting,

        // Alerts Error and Success
        todosError,
        submitError,
        successAlert,

        // Success
        submitSuccess: !submitError && !isSubmitting,

        // Actions
        fetchTodos,
        createTodo,
        updateTodo,
        deleteTodo,
        toggleTodoCompletion,
        updateFilters,
        clearAllAlertMessage,
        // Computed values
        totalTodos,
        completedTodos,
        pendingTodos,
    };
}