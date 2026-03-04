parser grammar GscParser;

options { tokenVocab=GscLexer; }

// Includes
preprocessorInclude
    : HASH INCLUDE includePath SEMICOLON
    | HASH USING_ANIMTREE LPAREN STRING RPAREN SEMICOLON
    ;

includePath
    : IDENTIFIER (BACKSLASH IDENTIFIER)*
    ;

script
    : (preprocessorInclude | globalAssignment | functionDecl | NEWLINE)* EOF
    ;

globalAssignment
    : IDENTIFIER EQUAL expression SEMICOLON
    ;

functionDecl
    : qualifiedName LPAREN paramList? RPAREN NEWLINE* block
    ;

paramList
    : NEWLINE* IDENTIFIER (NEWLINE* COMMA NEWLINE* IDENTIFIER)* NEWLINE*
    ;

expression
    : (MINUS | BANG)? primaryExpression 
      ( (PLUS | MINUS | STAR | SLASH | PERCENT) expression )*
    ;

primaryExpression
    : NUMBER
    | STRING
    | localizedString
    | vector
    | functionCall
    | qualifiedName
    | SCOPE IDENTIFIER
    | LPAREN expression RPAREN
    ;

vector
    : LPAREN expression COMMA expression COMMA expression RPAREN
    ;

localizedString
    : AMP? STRING
    ;

// Function bodies
block
    : LBRACE blockItem* RBRACE
    ;

blockItem
    : block                    // Nested blocks { }
    | switchStatement
    | controlStatement
    | label
    | functionCall SEMICOLON   // Identify calls for graph
    | RETURN expression? SEMICOLON // Helpful for call graphs
    | anyTokenExceptBrace      // Swallow other tokens safely
    ;

controlStatement
    : (IF | WHILE) LPAREN expression RPAREN blockItem
    | FOREACH LPAREN IDENTIFIER IN expression RPAREN blockItem
    | FOR LPAREN expression? SEMICOLON expression? SEMICOLON expression? RPAREN blockItem
    ;

label
    : (CASE expression | DEFAULT | IDENTIFIER) COLON
    ;

switchStatement
    : SWITCH LPAREN expression RPAREN LBRACE switchContents* RBRACE
    ;

switchContents
    : (CASE expression | DEFAULT) COLON (blockItem)*
    ;

// This rule allows any token EXCEPT the closing brace. 
// It prevents the parser from "eating" the end of the function.
anyTokenExceptBrace
    : ~(LBRACE | RBRACE) 
    ;

// Function calls
functionCall
    : (caller=qualifiedName DOT)? funcName=IDENTIFIER LPAREN argumentList? RPAREN  # NormalCall
    | (path=qualifiedName)? SCOPE funcName=IDENTIFIER                            # BarePointer
    ;

//argumentList
//    : (STRING | NUMBER | qualifiedName) (COMMA (STRING | NUMBER | qualifiedName))*
//    ;

argumentList
    : expression (COMMA expression)*
    ;

// Qualified names
qualifiedName
    : IDENTIFIER (BACKSLASH IDENTIFIER | SCOPE IDENTIFIER | DOT IDENTIFIER)*
    ;
