lexer grammar GscLexer;

// Comments
ML_COMMENT : '/*' .*? '*/' -> skip ;
SL_COMMENT : '//' ~[\r\n]* -> skip ;
DEBUG_BLOCK_COMMENT : '/#' .*? '#/' -> skip ;
DEBUG_LINE_COMMENT : '#' ~[\r\n]* -> skip ;

// Strings
STRING : '"' ( '\\' . | ~["\\] )* '"' ;

// Basic tokens
INCLUDE : 'include';
USING_ANIMTREE : 'using_animtree';
BACKSLASH : '\\';
HASH	  : '#';
LPAREN	  : '(';
RPAREN	  : ')';
LBRACE	  : '{';
RBRACE	  : '}';
COMMA	  : ',';
COLON	  : ':';
SEMICOLON : ';';
SCOPE	  : '::';
DOT		  : '.';
PLUS      : '+';
MINUS     : '-';
STAR      : '*';
SLASH     : '/';
PERCENT   : '%';
AMP       : '&';
PIPE      : '|';
BANG      : '!';
GT		  : '>';
LT		  : '<';
LE        : '<=';
GE        : '>=';
EQEQ      : '==';
NEQ       : '!=';
EQUAL	  : '=';
LBRACK	  : '[';
RBRACK	  : ']';

// Identifiers & numbers
IDENTIFIER : [a-zA-Z_][a-zA-Z0-9_]* ;
NUMBER : [0-9]* '.' [0-9]+ | [0-9]+ ;

// Whitespace
WS : [ \t]+ -> skip ;
NEWLINE : [\r\n]+ ;

THREAD      : 'thread';
CHILDTHREAD : 'childthread';
IF          : 'if';
ELSE        : 'else';
WHILE       : 'while';
FOR         : 'for';
WAIT        : 'wait';
RETURN      : 'return';
SWITCH		: 'switch';
CASE		: 'case';
DEFAULT		: 'default';

