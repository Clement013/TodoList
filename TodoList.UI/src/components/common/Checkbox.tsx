import React from 'react';
import { clsx } from 'clsx';
import { Check } from 'lucide-react';

interface CheckboxProps extends React.InputHTMLAttributes<HTMLInputElement> {
    label?: string;
    description?: string;
}

export const Checkbox: React.FC<CheckboxProps> = ({
    label,
    description,
    className,
    id,
    checked,
    ...props
}) => {
    const checkboxId = id || `checkbox-${Math.random().toString(36).slice(2, 9)}`;

    return (
        <div className="flex items-center">
            <div className="flex h-5 items-center">
                <div className="relative">
                    <input
                        id={checkboxId}
                        type="checkbox"
                        checked={checked}
                        className={clsx(
                            'sr-only',
                            className
                        )}
                        {...props}
                    />
                    <div
                        className={clsx(
                            'w-5 h-5 border-2 rounded cursor-pointer transition-colors duration-200',
                            checked
                                ? 'bg-primary-600 border-primary-600'
                                : 'border-gray-300 bg-white hover:border-gray-400'
                        )}
                        onClick={() => {
                            const event = new MouseEvent('click', { bubbles: true });
                            document.getElementById(checkboxId)?.dispatchEvent(event);
                        }}
                    >
                        {checked && (
                            <Check className="absolute left-0.5 top-0.5 h-4 w-4 text-white" strokeWidth={3} />
                        )}
                    </div>
                </div>
            </div>
            {(label || description) && (
                <div className="ml-3 flex">
                    {label && (
                        <label
                            htmlFor={checkboxId}
                            className="cursor-pointer text-sm font-medium text-gray-700"
                        >
                            {label}
                        </label>
                    )}
                    {description && (
                        <p className="text-sm text-gray-500">{description}</p>
                    )}
                </div>
            )}
        </div>
    );
};