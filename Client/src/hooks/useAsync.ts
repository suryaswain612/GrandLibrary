import { useState, useEffect } from 'react';

export interface AsyncState<T> {
  data: T | null;
  isLoading: boolean;
  error: Error | null;
}

export function useAsync<T>(asyncFn: () => Promise<T>, deps: any[] = []) {
  const [state, setState] = useState<AsyncState<T>>({
    data: null,
    isLoading: true,
    error: null
  });

  useEffect(() => {
    const abortController = new AbortController();
    setState(prev => ({ ...prev, isLoading: true }));

    asyncFn()
      .then(data => setState({ data, isLoading: false, error: null }))
      .catch(error => setState({ data: null, isLoading: false, error }));

    return () => abortController.abort();
  }, deps);

  return state;
}
