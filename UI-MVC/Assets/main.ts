import 'jquery';
import './main.css';
import { logInfo } from './ts/logger';

document.addEventListener('DOMContentLoaded', () => {
    document.body.style.visibility = 'visible';

    logInfo('DOM loaded - app started');
});

console.log('Loaded main.ts');