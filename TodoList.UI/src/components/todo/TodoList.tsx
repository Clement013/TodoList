import React from 'react';
import { TodoItem } from './TodoItem';
import { Todo } from '@/types/todo.types';

interface TodoListProps {
    todos: Todo[];
    onToggleComplete: (todo: Todo) => Promise<boolean>;
    onEdit: (todo: Todo) => void;
    onDelete: (id: number) => Promise<boolean>;
    isUpdating: boolean;
}

export const TodoList: React.FC<TodoListProps> = ({
    todos,
    onToggleComplete,
    onEdit,
    onDelete,
    isUpdating,
}) => {
    if (todos.length === 0) {
        return (
            <div className="py-12 text-center">
                <div className="mx-auto mb-4 flex h-24 w-24 items-center justify-center rounded-full bg-gray-100">
                    <svg
                        className="h-12 w-12 text-gray-400"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                    >
                        <path
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            strokeWidth={1}
                            d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
                        />
                    </svg>
                </div>
                <h3 className="mb-2 text-lg font-medium text-gray-900">No todos found</h3>
                <p className="text-gray-500">
                    Get started by creating your first todo item.
                </p>
            </div>
        );
    }

    return (
        <div className="space-y-4">
            {todos.map((todo) => (
                <TodoItem
                    key={todo.id}
                    todo={todo}
                    onToggleComplete={onToggleComplete}
                    onEdit={onEdit}
                    onDelete={onDelete}
                    isUpdating={isUpdating}
                />
            ))}
        </div>
    );
};