import { useState, useCallback } from 'react';
import { handleApiError } from '@/services/api';
import { LoadingState } from '@/types/api.types';

// Generic hook for API calls with loading and error states
export function useApi() {
    const [state, setState] = useState<LoadingState>({
        isLoading: false,
        error: null,
    });

    const execute = useCallback(async<T> (
        apiCall: () => Promise<T>
    ): Promise<T | null> => {
        try {
            setState({ isLoading: true, error: null });
            const result = await apiCall();
            setState({ isLoading: false, error: null });
            return result;
        } catch (error) {
            const apiError = handleApiError(error);
            setState({ isLoading: false, error: apiError.message });
            return null;
        }
    }, []);

    const clearError = useCallback(() => {
        setState(prev => ({ ...prev, error: null }));
    }, []);

    return {
        isLoading: state.isLoading,
        error: state.error,
        execute,
        clearError,
    };
}