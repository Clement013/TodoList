import React from 'react';
import { clsx } from 'clsx';
import { Edit2, Trash2, Calendar } from 'lucide-react';
import { Button } from '@/components/common/Button';
import { Checkbox } from '@/components/common/Checkbox';
import { Todo } from '@/types/todo.types';

interface TodoItemProps {
    todo: Todo;
    onToggleComplete: (todo: Todo) => Promise<boolean>;
    onEdit: (todo: Todo) => void;
    onDelete: (id: number) => Promise<boolean>;
    isUpdating: boolean;
}

export const TodoItem: React.FC<TodoItemProps> = ({
    todo,
    onToggleComplete,
    onEdit,
    onDelete,
    isUpdating,
}) => {
    const formatDate = (dateString: string) => {
        return new Date(dateString).toLocaleString('en-US', {
            year: 'numeric',
            month: 'short',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
        });
    };

    const handleToggleComplete = async () => {
        await onToggleComplete(todo);
    };

    const handleDelete = async () => {
        if (window.confirm('Are you sure you want to delete this todo?')) {
            await onDelete(todo.id);
        }
    };

    return (
        <div className={clsx(
            'bg-white rounded-lg border border-gray-200 p-4 shadow-sm hover:shadow-md transition-shadow duration-200',
            todo.isCompleted && 'opacity-75'
        )}>
            <div className="flex items-start space-x-3">
                {/* Checkbox */}
                <div className="flex-shrink-0 pt-1">
                    <Checkbox
                        checked={todo.isCompleted}
                        onChange={handleToggleComplete}
                        disabled={isUpdating}
                    />
                </div>

                {/* Content */}
                <div className="min-w-0 flex-1">
                    <h3 className={clsx(
                        'text-lg font-medium',
                        todo.isCompleted
                            ? 'text-gray-500 line-through'
                            : 'text-gray-900'
                    )}>
                        {todo.title}
                    </h3>

                    <p className={clsx(
                        'mt-1 text-sm',
                        todo.isCompleted
                            ? 'text-gray-400 line-through'
                            : 'text-gray-600'
                    )}>
                        {todo.description}
                    </p>

                    {/* Metadata */}
                    <div className="mt-2 flex items-center space-x-4 text-xs text-gray-500">
                        <div className="flex items-center space-x-1">
                            <Calendar className="h-3 w-3" />
                            <span>Created: {formatDate(todo.createdAt)}</span>
                        </div>
                        {todo.updatedAt !== todo.createdAt && (
                            <div className="flex items-center space-x-1">
                                <Calendar className="h-3 w-3" />
                                <span>Updated: {formatDate(todo.updatedAt)}</span>
                            </div>
                        )}
                    </div>

                    {/* Status Badge */}
                    <div className="mt-2">
                        <span className={clsx(
                            'inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium',
                            todo.isCompleted
                                ? 'bg-success-100 text-success-800'
                                : 'bg-yellow-100 text-yellow-800'
                        )}>
                            {todo.isCompleted ? 'Completed' : 'Pending'}
                        </span>
                    </div>
                </div>

                {/* Actions */}
                <div className="flex flex-shrink-0 items-center space-x-2">
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => onEdit(todo)}
                        disabled={isUpdating}
                        className="text-primary-600 hover:text-primary-700"
                    >
                        <Edit2 className="h-4 w-4" />
                    </Button>
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={handleDelete}
                        disabled={isUpdating}
                        className="text-danger-600 hover:text-danger-700"
                    >
                        <Trash2 className="h-4 w-4" />
                    </Button>
                </div>
            </div>
        </div>
    );
};