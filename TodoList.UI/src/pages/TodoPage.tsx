import React, { useState } from 'react';
import { Plus, RefreshCw } from 'lucide-react';
import { Button } from '@/components/common/Button';
import { Modal } from '@/components/common/Modal';
import { Alert } from '@/components/common/Alert';
import { Loading } from '@/components/common/Loading';
import { TodoForm } from '@/components/todo/TodoForm';
import { TodoList } from '@/components/todo/TodoList';
import { TodoFiltersComponent } from '@/components/todo/TodoFilters';
import { useTodos } from '@/hooks/useTodos';
import { Todo, TodoFormData, CreateTodoRequest, UpdateTodoRequest } from '@/types/todo.types';

export const TodoPage: React.FC = () => {
    const {
        todos,
        filters,
        isLoadingTodos,
        isSubmitting,
        todosError,
        submitError,
        successAlert,
        fetchTodos,
        createTodo,
        updateTodo,
        deleteTodo,
        toggleTodoCompletion,
        updateFilters,
        clearAllAlertMessage,
        totalTodos,
        completedTodos,
        pendingTodos,
    } = useTodos();

    const [isCreateModalOpen, setIsCreateModalOpen] = useState(false);
    const [isEditModalOpen, setIsEditModalOpen] = useState(false);
    const [editingTodo, setEditingTodo] = useState<Todo | null>(null);

    const handleCreateTodo = async (formData: TodoFormData): Promise<boolean> => {
        const todoData: CreateTodoRequest = {
            title: formData.title,
            description: formData.description,
            isCompleted: formData.isCompleted,
        };

        const success = await createTodo(todoData);
        if (success) {
            setIsCreateModalOpen(false);
        }
        return success;
    };

    const handleUpdateTodo = async (formData: TodoFormData): Promise<boolean> => {
        if (!editingTodo) return false;

        const todoData: UpdateTodoRequest = {
            id: editingTodo.id,
            title: formData.title,
            description: formData.description,
            isCompleted: formData.isCompleted,
        };

        const success = await updateTodo(todoData);
        if (success) {
            setIsEditModalOpen(false);
            setEditingTodo(null);
        }
        return success;
    };

    const handleEditTodo = (todo: Todo) => {
        setEditingTodo(todo);
        setIsEditModalOpen(true);
    };

    const handleCloseModals = () => {
        setIsCreateModalOpen(false);
        setIsEditModalOpen(false);
        setEditingTodo(null);
    };

    const handleRefresh = () => {
        clearAllAlertMessage();
        fetchTodos();
    };

    return (
        <div className="min-h-screen bg-gray-50 py-8">
            <div className="mx-auto max-w-6xl px-4 sm:px-6 lg:px-8">
                {/* Header */}
                <div className="mb-8">
                    <div className="flex items-center justify-between">
                        <div>
                            <h1 className="text-3xl font-bold text-gray-900">Todo List</h1>
                            <p className="mt-1 text-gray-600">
                                Manage your tasks efficiently and stay organized
                            </p>
                        </div>
                        <div className="flex space-x-3">
                            <Button
                                variant="secondary"
                                onClick={handleRefresh}
                                disabled={isLoadingTodos}
                                className="flex items-center space-x-2"
                            >
                                <RefreshCw className={`w-4 h-4 ${isLoadingTodos ? 'animate-spin' : ''}`} />
                                <span>Refresh</span>
                            </Button>
                            <Button
                                onClick={() => setIsCreateModalOpen(true)}
                                className="flex items-center space-x-2"
                            >
                                <Plus className="h-4 w-4" />
                                <span>Add Todo</span>
                            </Button>
                        </div>
                    </div>
                </div>

                {/* Error Alerts */}
                {todosError && (
                    <div className="animate-fade-in-out fixed bottom-4 right-4 z-50 min-w-80">
                        <Alert
                            type="error"
                            title="Failed to load todos"
                            message={todosError}
                            onClose={clearAllAlertMessage}
                        />
                    </div>
                )}

                {submitError && (
                    <div className="animate-fade-in-out fixed bottom-4 right-4 z-50 min-w-80">
                        <Alert
                            type="error"
                            title="Operation failed"
                            message={submitError}
                            onClose={clearAllAlertMessage}
                        />
                    </div>
                )}
                {/* Success Alert */}
                {successAlert.isSuccess && (
                    <div className="animate-fade-in-out fixed bottom-4 right-4 z-50 min-w-80">
                        <Alert
                            type="success"
                            title="Success"
                            message={successAlert.message}
                            onClose={clearAllAlertMessage}
                            autoClose={true}
                            key={successAlert.key}
                            className="rounded-lg border border-gray-300 shadow-lg"
                        />
                    </div>
                )}
                {/*<div className="animate-fade-in-out fixed bottom-4 right-4 z-50 min-w-80 rounded-lg border border-gray-300 bg-white shadow-lg">*/}
                {/*    <Alert*/}
                {/*        type="success"*/}
                {/*        title="Success"*/}
                {/*        message="test"*/}
                {/*        autoClose={false}*/}
                {/*    />*/}
                {/*</div>*/}
                {/*<div className="animate-fade-in-out fixed bottom-4 right-4 z-50 min-w-80">*/}
                {/*    <Alert*/}
                {/*        type="success"*/}
                {/*        title="Success"*/}
                {/*        message="test"*/}
                {/*        autoClose={false}*/}
                {/*    />*/}
                {/*</div>*/}
                <div className="grid grid-cols-1 gap-6 lg:grid-cols-4">
                    {/* Filters Sidebar */}
                    <div className="lg:col-span-1">
                        <TodoFiltersComponent
                            filters={filters}
                            onFiltersChange={updateFilters}
                            totalTodos={totalTodos}
                            completedTodos={completedTodos}
                            pendingTodos={pendingTodos}
                        />
                    </div>

                    {/* Todo List */}
                    <div className="lg:col-span-3">
                        {isLoadingTodos ? (
                            <div className="rounded-lg border border-gray-200 bg-white p-8">
                                <Loading size="lg" text="Loading todos..." />
                            </div>
                        ) : (
                            <TodoList
                                todos={todos}
                                onToggleComplete={toggleTodoCompletion}
                                onEdit={handleEditTodo}
                                onDelete={deleteTodo}
                                isUpdating={isSubmitting}
                            />
                        )}
                    </div>
                </div>

                {/* Create Todo Modal */}
                <Modal
                    isOpen={isCreateModalOpen}
                    onClose={handleCloseModals}
                    title="Create New Todo"
                    size="md"
                >
                    <TodoForm
                        onSubmit={handleCreateTodo}
                        onCancel={handleCloseModals}
                        isSubmitting={isSubmitting}
                    />
                </Modal>

                {/* Edit Todo Modal */}
                <Modal
                    isOpen={isEditModalOpen}
                    onClose={handleCloseModals}
                    title="Edit Todo"
                    size="md"
                >
                    <TodoForm
                        initialData={editingTodo}
                        onSubmit={handleUpdateTodo}
                        onCancel={handleCloseModals}
                        isSubmitting={isSubmitting}
                    />
                </Modal>
            </div>
        </div>
    );
};