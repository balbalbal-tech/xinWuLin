
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000064ae3e:
  64ae3e:	55                   	push   rbp
  64ae3f:	48 89 e5             	mov    rbp,rsp
  64ae42:	53                   	push   rbx
  64ae43:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  64ae4a:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  64ae51:	89 b5 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],esi
  64ae57:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  64ae5e:	0f 8e a2 03 00 00    	jle    64b206
  64ae64:	48 8b 05 95 31 84 01 	mov    rax,QWORD PTR [rip+0x1843195]        # 1e8e000
  64ae6b:	48 89 c7             	mov    rdi,rax
  64ae6e:	e8 5f ca f8 ff       	call   5d78d2
  64ae73:	48 89 c1             	mov    rcx,rax
  64ae76:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  64ae7c:	48 63 d0             	movsxd rdx,eax
  64ae7f:	48 89 d0             	mov    rax,rdx
  64ae82:	48 c1 e0 03          	shl    rax,0x3
  64ae86:	48 01 d0             	add    rax,rdx
  64ae89:	48 c1 e0 05          	shl    rax,0x5
  64ae8d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  64ae91:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  64ae95:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64ae99:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64ae9f:	83 f8 01             	cmp    eax,0x1
  64aea2:	74 22                	je     64aec6
  64aea4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aea8:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64aeae:	83 f8 02             	cmp    eax,0x2
  64aeb1:	74 13                	je     64aec6
  64aeb3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aeb7:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64aebd:	83 f8 03             	cmp    eax,0x3
  64aec0:	0f 85 43 03 00 00    	jne    64b209
  64aec6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aeca:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  64aece:	48 85 c0             	test   rax,rax
  64aed1:	0f 84 35 03 00 00    	je     64b20c
  64aed7:	c6 45 90 2b          	mov    BYTE PTR [rbp-0x70],0x2b
  64aedb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aedf:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64aee5:	88 45 91             	mov    BYTE PTR [rbp-0x6f],al
  64aee8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aeec:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  64aef0:	88 45 92             	mov    BYTE PTR [rbp-0x6e],al
  64aef3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64aef7:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  64aefb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64aefe:	48 83 c0 10          	add    rax,0x10
  64af02:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64af05:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  64af09:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  64af0d:	be 00 00 00 00       	mov    esi,0x0
  64af12:	48 89 d7             	mov    rdi,rdx
  64af15:	ff d0                	call   rax
  64af17:	66 89 45 93          	mov    WORD PTR [rbp-0x6d],ax
  64af1b:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  64af21:	89 c6                	mov    esi,eax
  64af23:	48 8b 05 d6 30 84 01 	mov    rax,QWORD PTR [rip+0x18430d6]        # 1e8e000
  64af2a:	48 89 c7             	mov    rdi,rax
  64af2d:	e8 70 e0 00 00       	call   658fa2
  64af32:	89 45 9d             	mov    DWORD PTR [rbp-0x63],eax
  64af35:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64af39:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  64af3c:	89 45 a1             	mov    DWORD PTR [rbp-0x5f],eax
  64af3f:	48 8d 55 88          	lea    rdx,[rbp-0x78]
  64af43:	48 8d 4d 8c          	lea    rcx,[rbp-0x74]
  64af47:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64af4b:	48 89 ce             	mov    rsi,rcx
  64af4e:	48 89 c7             	mov    rdi,rax
  64af51:	e8 5e cb f8 ff       	call   5d7ab4
  64af56:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  64af59:	89 45 95             	mov    DWORD PTR [rbp-0x6b],eax
  64af5c:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  64af5f:	89 45 99             	mov    DWORD PTR [rbp-0x67],eax
  64af62:	48 8b 05 ff 2f 84 01 	mov    rax,QWORD PTR [rip+0x1842fff]        # 1e8df68
  64af69:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  64af6c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64af70:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  64af73:	48 98                	cdqe
  64af75:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  64af7c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  64af80:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  64af84:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64af88:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  64af8c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64af90:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  64af96:	48 98                	cdqe
  64af98:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  64af9f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  64afa3:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  64afa7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64afab:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  64afaf:	c7 45 cc ff ff ff ff 	mov    DWORD PTR [rbp-0x34],0xffffffff
  64afb6:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  64afba:	78 45                	js     64b001
  64afbc:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  64afbf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64afc3:	48 63 d2             	movsxd rdx,edx
  64afc6:	48 83 c2 48          	add    rdx,0x48
  64afca:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  64afce:	85 c0                	test   eax,eax
  64afd0:	0f 88 1a 02 00 00    	js     64b1f0
  64afd6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64afda:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  64afde:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  64afe1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64afe5:	48 63 c9             	movsxd rcx,ecx
  64afe8:	48 83 c1 48          	add    rcx,0x48
  64afec:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  64aff0:	48 98                	cdqe
  64aff2:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  64aff9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  64affd:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  64b001:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64b005:	48 05 c8 00 00 00    	add    rax,0xc8
  64b00b:	48 89 c7             	mov    rdi,rax
  64b00e:	e8 95 73 ea ff       	call   4f23a8
  64b013:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64b017:	e9 c2 01 00 00       	jmp    64b1de
  64b01c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64b020:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  64b023:	48 8b 05 9e 34 84 01 	mov    rax,QWORD PTR [rip+0x184349e]        # 1e8e4c8
  64b02a:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  64b031:	89 d6                	mov    esi,edx
  64b033:	48 89 c7             	mov    rdi,rax
  64b036:	e8 01 9f e8 ff       	call   4d4f3c
  64b03b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64b03f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  64b044:	0f 84 84 01 00 00    	je     64b1ce
  64b04a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64b04e:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  64b054:	85 c0                	test   eax,eax
  64b056:	0f 88 72 01 00 00    	js     64b1ce
  64b05c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64b060:	8b 58 50             	mov    ebx,DWORD PTR [rax+0x50]
  64b063:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64b067:	48 89 c7             	mov    rdi,rax
  64b06a:	e8 5b ee e6 ff       	call   4b9eca
  64b06f:	39 c3                	cmp    ebx,eax
  64b071:	74 25                	je     64b098
  64b073:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64b077:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64b07d:	83 f8 02             	cmp    eax,0x2
  64b080:	74 16                	je     64b098
  64b082:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64b086:	8b 80 8c 00 00 00    	mov    eax,DWORD PTR [rax+0x8c]
  64b08c:	83 f8 03             	cmp    eax,0x3
  64b08f:	74 07                	je     64b098
  64b091:	b8 01 00 00 00       	mov    eax,0x1
  64b096:	eb 05                	jmp    64b09d
  64b098:	b8 00 00 00 00       	mov    eax,0x0
  64b09d:	84 c0                	test   al,al
  64b09f:	0f 84 f8 00 00 00    	je     64b19d
  64b0a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64b0a9:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64b0af:	48 8b 05 12 34 84 01 	mov    rax,QWORD PTR [rip+0x1843412]        # 1e8e4c8
  64b0b6:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64b0bd:	89 d6                	mov    esi,edx
  64b0bf:	48 89 c7             	mov    rdi,rax
  64b0c2:	e8 67 03 e7 ff       	call   4bb42e
  64b0c7:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64b0cb:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  64b0d0:	0f 84 f1 00 00 00    	je     64b1c7
  64b0d6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64b0da:	48 05 c0 01 00 00    	add    rax,0x1c0
  64b0e0:	be c3 00 00 00       	mov    esi,0xc3
  64b0e5:	48 89 c7             	mov    rdi,rax
  64b0e8:	e8 4d 97 e8 ff       	call   4d483a
  64b0ed:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  64b0f0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  64b0f4:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  64b0f7:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  64b0fa:	0f 8f ca 00 00 00    	jg     64b1ca
  64b100:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64b104:	48 05 c0 01 00 00    	add    rax,0x1c0
  64b10a:	be 50 00 00 00       	mov    esi,0x50
  64b10f:	48 89 c7             	mov    rdi,rax
  64b112:	e8 23 97 e8 ff       	call   4d483a
  64b117:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64b11a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64b11e:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  64b122:	48 8d 4d 84          	lea    rcx,[rbp-0x7c]
  64b126:	48 89 ce             	mov    rsi,rcx
  64b129:	48 89 c7             	mov    rdi,rax
  64b12c:	e8 59 4b fb ff       	call   5ffc8a
  64b131:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  64b134:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  64b137:	89 d1                	mov    ecx,edx
  64b139:	29 c1                	sub    ecx,eax
  64b13b:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  64b13e:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  64b141:	89 d3                	mov    ebx,edx
  64b143:	29 c3                	sub    ebx,eax
  64b145:	89 d8                	mov    eax,ebx
  64b147:	89 ca                	mov    edx,ecx
  64b149:	0f af d0             	imul   edx,eax
  64b14c:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  64b14f:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  64b152:	89 cb                	mov    ebx,ecx
  64b154:	29 c3                	sub    ebx,eax
  64b156:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  64b159:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  64b15c:	89 ce                	mov    esi,ecx
  64b15e:	29 c6                	sub    esi,eax
  64b160:	89 f0                	mov    eax,esi
  64b162:	0f af c3             	imul   eax,ebx
  64b165:	8d 04 02             	lea    eax,[rdx+rax*1]
  64b168:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  64b16c:	f2 0f 2a 4d ec       	cvtsi2sd xmm1,DWORD PTR [rbp-0x14]
  64b171:	f2 0f 10 15 77 dd d5 	movsd  xmm2,QWORD PTR [rip+0xd5dd77]        # 13a8ef0
  64b178:	00 
  64b179:	f2 0f 59 d1          	mulsd  xmm2,xmm1
  64b17d:	f2 0f 2a 4d ec       	cvtsi2sd xmm1,DWORD PTR [rbp-0x14]
  64b182:	f2 0f 10 1d 66 dd d5 	movsd  xmm3,QWORD PTR [rip+0xd5dd66]        # 13a8ef0
  64b189:	00 
  64b18a:	f2 0f 59 cb          	mulsd  xmm1,xmm3
  64b18e:	f2 0f 59 ca          	mulsd  xmm1,xmm2
  64b192:	66 0f 2e c1          	ucomisd xmm0,xmm1
  64b196:	0f 97 c0             	seta   al
  64b199:	84 c0                	test   al,al
  64b19b:	75 30                	jne    64b1cd
  64b19d:	48 8b 05 24 33 84 01 	mov    rax,QWORD PTR [rip+0x1843324]        # 1e8e4c8
  64b1a4:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64b1ab:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  64b1af:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  64b1b5:	48 8d 5d 90          	lea    rbx,[rbp-0x70]
  64b1b9:	ba 15 00 00 00       	mov    edx,0x15
  64b1be:	48 89 de             	mov    rsi,rbx
  64b1c1:	89 cf                	mov    edi,ecx
  64b1c3:	ff d0                	call   rax
  64b1c5:	eb 07                	jmp    64b1ce
  64b1c7:	90                   	nop
  64b1c8:	eb 04                	jmp    64b1ce
  64b1ca:	90                   	nop
  64b1cb:	eb 01                	jmp    64b1ce
  64b1cd:	90                   	nop
  64b1ce:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64b1d2:	48 89 c7             	mov    rdi,rax
  64b1d5:	e8 32 71 ea ff       	call   4f230c
  64b1da:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64b1de:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  64b1e3:	0f 95 c0             	setne  al
  64b1e6:	84 c0                	test   al,al
  64b1e8:	0f 85 2e fe ff ff    	jne    64b01c
  64b1ee:	eb 01                	jmp    64b1f1
  64b1f0:	90                   	nop
  64b1f1:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  64b1f5:	83 7d cc 07          	cmp    DWORD PTR [rbp-0x34],0x7
  64b1f9:	0f 9e c0             	setle  al
  64b1fc:	84 c0                	test   al,al
  64b1fe:	0f 85 b2 fd ff ff    	jne    64afb6
  64b204:	eb 07                	jmp    64b20d
  64b206:	90                   	nop
  64b207:	eb 04                	jmp    64b20d
  64b209:	90                   	nop
  64b20a:	eb 01                	jmp    64b20d
  64b20c:	90                   	nop
  64b20d:	48 81 c4 88 00 00 00 	add    rsp,0x88
  64b214:	5b                   	pop    rbx
  64b215:	c9                   	leave
  64b216:	c3                   	ret
