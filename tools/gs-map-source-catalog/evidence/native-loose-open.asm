
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f80fce <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x19d4>:
  f80fce:	55                   	push   rbp
  f80fcf:	48 89 e5             	mov    rbp,rsp
  f80fd2:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  f80fd9:	48 89 bd d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdi
  f80fe0:	48 89 b5 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rsi
  f80fe7:	89 95 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],edx
  f80fed:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  f80ff4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f80ff7:	48 83 c0 58          	add    rax,0x58
  f80ffb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f80ffe:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  f81005:	48 89 d7             	mov    rdi,rdx
  f81008:	ff d0                	call   rax
  f8100a:	48 8b 95 d0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x130]
  f81011:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f81018:	48 89 d6             	mov    rsi,rdx
  f8101b:	48 89 c7             	mov    rdi,rax
  f8101e:	e8 bc 50 fd ff       	call   f560df <_ZN17KStateChessConfigD1Ev@@Base+0x2219>
  f81023:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f8102a:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8102e:	eb 17                	jmp    f81047 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1a4d>
  f81030:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f81034:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f81037:	3c 5c                	cmp    al,0x5c
  f81039:	75 07                	jne    f81042 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1a48>
  f8103b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8103f:	c6 00 2f             	mov    BYTE PTR [rax],0x2f
  f81042:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  f81047:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8104b:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f8104e:	84 c0                	test   al,al
  f81050:	0f 95 c0             	setne  al
  f81053:	84 c0                	test   al,al
  f81055:	75 d9                	jne    f81030 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1a36>
  f81057:	48 8d 05 82 df 5f 00 	lea    rax,[rip+0x5fdf82]        # 157efe0 <__ucl_copyright@@Base+0x1fa0>
  f8105e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f81062:	83 bd cc fe ff ff 00 	cmp    DWORD PTR [rbp-0x134],0x0
  f81069:	74 35                	je     f810a0 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1aa6>
  f8106b:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f81072:	be 00 00 00 00       	mov    esi,0x0
  f81077:	48 89 c7             	mov    rdi,rax
  f8107a:	e8 e6 55 fd ff       	call   f56665 <_ZN17KStateChessConfigD1Ev@@Base+0x279f>
  f8107f:	85 c0                	test   eax,eax
  f81081:	0f 95 c0             	setne  al
  f81084:	84 c0                	test   al,al
  f81086:	74 0d                	je     f81095 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1a9b>
  f81088:	48 8d 05 54 df 5f 00 	lea    rax,[rip+0x5fdf54]        # 157efe3 <__ucl_copyright@@Base+0x1fa3>
  f8108f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f81093:	eb 0b                	jmp    f810a0 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1aa6>
  f81095:	48 8d 05 4b df 5f 00 	lea    rax,[rip+0x5fdf4b]        # 157efe7 <__ucl_copyright@@Base+0x1fa7>
  f8109c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f810a0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f810a4:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f810ab:	48 89 d6             	mov    rsi,rdx
  f810ae:	48 89 c7             	mov    rdi,rax
  f810b1:	e8 52 b1 4c ff       	call   44c208 <fopen@plt>
  f810b6:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  f810bd:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f810c1:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  f810c8:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f810cc:	48 85 c0             	test   rax,rax
  f810cf:	75 68                	jne    f81139 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1b3f>
  f810d1:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f810d8:	eb 23                	jmp    f810fd <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1b03>
  f810da:	80 7d fb 40          	cmp    BYTE PTR [rbp-0x5],0x40
  f810de:	7e 19                	jle    f810f9 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1aff>
  f810e0:	80 7d fb 5a          	cmp    BYTE PTR [rbp-0x5],0x5a
  f810e4:	7f 13                	jg     f810f9 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1aff>
  f810e6:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f810e9:	0f b6 55 fb          	movzx  edx,BYTE PTR [rbp-0x5]
  f810ed:	83 c2 20             	add    edx,0x20
  f810f0:	48 98                	cdqe
  f810f2:	88 94 05 e0 fe ff ff 	mov    BYTE PTR [rbp+rax*1-0x120],dl
  f810f9:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f810fd:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f81100:	48 98                	cdqe
  f81102:	0f b6 84 05 e0 fe ff 	movzx  eax,BYTE PTR [rbp+rax*1-0x120]
  f81109:	ff 
  f8110a:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  f8110d:	80 7d fb 00          	cmp    BYTE PTR [rbp-0x5],0x0
  f81111:	0f 95 c0             	setne  al
  f81114:	84 c0                	test   al,al
  f81116:	75 c2                	jne    f810da <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1ae0>
  f81118:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8111c:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f81123:	48 89 d6             	mov    rsi,rdx
  f81126:	48 89 c7             	mov    rdi,rax
  f81129:	e8 da b0 4c ff       	call   44c208 <fopen@plt>
  f8112e:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  f81135:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f81139:	83 bd cc fe ff ff 00 	cmp    DWORD PTR [rbp-0x134],0x0
  f81140:	74 1e                	je     f81160 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1b66>
  f81142:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  f81149:	48                   	rex.W
  f8114a:	8b                   	.byte 0x8b
  f8114b:	40                   	rex
