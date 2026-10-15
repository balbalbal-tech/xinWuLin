# Excerpt of the fixed original ELF; not a complete function.
  f94a86:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f94a8d:	48 83 e8 30          	sub    rax,0x30
  f94a91:	8b 00                	mov    eax,DWORD PTR [rax]
  f94a93:	83 f8 02             	cmp    eax,0x2
  f94a96:	74 16                	je     f94aae <lua_dostring@@Base+0xb16e>
  f94a98:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f94a9f:	48 8d 35 5f b6 5e 00 	lea    rsi,[rip+0x5eb65f]        # 1580105 <luaO_nilobject@@Base+0xc95>
  f94aa6:	48 89 c7             	mov    rdi,rax
  f94aa9:	e8 8a 4f ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f94aae:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  f94ab5:	48 83 e8 30          	sub    rax,0x30
  f94ab9:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  f94ac0:	48 83 ea 30          	sub    rdx,0x30
  f94ac4:	f2 0f 10 4a 08       	movsd  xmm1,QWORD PTR [rdx+0x8]
  f94ac9:	48 8b 95 38 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xc8]
  f94ad0:	48 83 ea 10          	sub    rdx,0x10
  f94ad4:	f2 0f 10 42 08       	movsd  xmm0,QWORD PTR [rdx+0x8]
  f94ad9:	f2 0f 58 c1          	addsd  xmm0,xmm1
  f94add:	f2 0f 11 40 08       	movsd  QWORD PTR [rax+0x8],xmm0
  f94ae2:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
