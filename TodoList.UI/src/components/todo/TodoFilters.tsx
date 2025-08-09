import React from 'react';
import { Search, Filter } from 'lucide-react';
import { Input } from '@/components/common/Input';
import { Checkbox } from '@/components/common/Checkbox';
import { TodoFilters } from '@/types/todo.types';

interface TodoFiltersProps {
    filters: TodoFilters;
    onFiltersChange: (filters: Partial<TodoFilters>) => void;
    totalTodos: number;
    completedTodos: number;
    pendingTodos: number;
}

export const TodoFiltersComponent: React.FC<TodoFiltersProps> = ({
    filters,
    onFiltersChange,
    totalTodos,
    completedTodos,
    pendingTodos,
}) => {
    return (
        <div className="bg-white rounded-lg border border-gray-200 p-4 shadow-sm space-y-4">
            {/* Search */}
            <div className="relative">
                <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                    <Search className="h-4 w-4 text-gray-400" />
                </div>
                <Input
                    placeholder="Search todos..."
                    value={filters.searchTerm}
                    onChange={(e) => onFiltersChange({ searchTerm: e.target.value })}
                    className="pl-10"
                />
            </div>

            {/* Filter Options */}
            <div className="space-y-3">
                <div className="flex items-center space-x-2">
                    <Filter className="h-4 w-4 text-gray-500" />
                    <span className="text-sm font-medium text-gray-700">Filter by status:</span>
                </div>

                <div className="space-y-2 ml-6">
                    <Checkbox
                        label={`Show completed (${completedTodos})`}
                        checked={filters.showCompleted}
                        onChange={(e) => onFiltersChange({ showCompleted: e.target.checked })}
                    />
                    <Checkbox
                        label={`Show pending (${pendingTodos})`}
                        checked={filters.showPending}
                        onChange={(e) => onFiltersChange({ showPending: e.target.checked })}
                    />
                </div>
            </div>

            {/* Statistics */}
            <div className="pt-3 border-t border-gray-200">
                <div className="grid grid-cols-3 gap-4 text-center">
                    <div>
                        <div className="text-lg font-semibold text-gray-900">{totalTodos}</div>
                        <div className="text-xs text-gray-500">Total</div>
                    </div>
                    <div>
                        <div className="text-lg font-semibold text-success-600">{completedTodos}</div>
                        <div className="text-xs text-gray-500">Completed</div>
                    </div>
                    <div>
                        <div className="text-lg font-semibold text-yellow-600">{pendingTodos}</div>
                        <div className="text-xs text-gray-500">Pending</div>
                    </div>
                </div>
            </div>
        </div>
    );
};