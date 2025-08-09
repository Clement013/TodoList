import React, { useState, useEffect } from 'react';
import { Button } from '@/components/common/Button';
import { Input } from '@/components/common/Input';
import { Textarea } from '@/components/common/Textarea';
import { Checkbox } from '@/components/common/Checkbox';
import { Todo, TodoFormData } from '@/types/todo.types';

interface TodoFormProps {
    initialData?: Todo | null;
    onSubmit: (data: TodoFormData) => Promise<boolean>;
    onCancel: () => void;
    isSubmitting: boolean;
}

export const TodoForm: React.FC<TodoFormProps> = ({
    initialData,
    onSubmit,
    onCancel,
    isSubmitting,
}) => {
    const [formData, setFormData] = useState<TodoFormData>({
        title: '',
        description: '',
        isCompleted: false,
    });

    const [errors, setErrors] = useState<Partial<TodoFormData>>({});

    // Initialize form with existing data when editing
    useEffect(() => {
        if (initialData) {
            setFormData({
                title: initialData.title,
                description: initialData.description,
                isCompleted: initialData.isCompleted,
            });
        } else {
            setFormData({
                title: '',
                description: '',
                isCompleted: false,
            });
        }
        setErrors({});
    }, [initialData]);

    const validateForm = (): boolean => {
        const newErrors: Partial<TodoFormData> = {};

        if (!formData.title.trim()) {
            newErrors.title = 'Title is required';
        } else if (formData.title.trim().length < 3) {
            newErrors.title = 'Title must be at least 3 characters long';
        }

        //if (!formData.description.trim()) {
        //    newErrors.description = 'Description is required';
        //} else if (formData.description.trim().length < 5) {
        //    newErrors.description = 'Description must be at least 5 characters long';
        //}

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();

        if (!validateForm()) {
            return;
        }

        const success = await onSubmit({
            title: formData.title.trim(),
            description: formData.description.trim(),
            isCompleted: formData.isCompleted,
        });

        if (success) {
            // Reset form if creating new todo
            if (!initialData) {
                setFormData({
                    title: '',
                    description: '',
                    isCompleted: false,
                });
            }
        }
    };

    const handleInputChange = (field: keyof TodoFormData, value: string | boolean) => {
        setFormData(prev => ({ ...prev, [field]: value }));
        // Clear error when user starts typing
        if (errors[field]) {
            setErrors(prev => ({ ...prev, [field]: undefined }));
        }
    };

    return (
        <form onSubmit={handleSubmit} className="space-y-4">
            <Input
                label="Title"
                placeholder="Enter todo title..."
                value={formData.title}
                onChange={(e) => handleInputChange('title', e.target.value)}
                error={errors.title}
                disabled={isSubmitting}
                required
            />

            <Textarea
                label="Description"
                placeholder="Enter todo description..."
                value={formData.description}
                onChange={(e) => handleInputChange('description', e.target.value)}
                error={errors.description}
                disabled={isSubmitting}
                rows={4}
            />

            <Checkbox
                label="Mark as completed"
                checked={formData.isCompleted}
                onChange={(e) => handleInputChange('isCompleted', e.target.checked)}
                disabled={isSubmitting}
            />

            <div className="flex justify-end space-x-3 pt-4">
                <Button
                    type="button"
                    variant="ghost"
                    onClick={onCancel}
                    disabled={isSubmitting}
                >
                    Cancel
                </Button>
                <Button
                    type="submit"
                    isLoading={isSubmitting}
                    disabled={isSubmitting}
                >
                    {initialData ? 'Update Todo' : 'Create Todo'}
                </Button>
            </div>
        </form>
    );
};