  5c8e24:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8e2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8e31:	be 3a 01 00 00       	mov    esi,0x13a
  5c8e36:	48 89 c7             	mov    rdi,rax
  5c8e39:	e8 fc b9 f0 ff       	call   4d483a
  5c8e3e:	85 c0                	test   eax,eax
  5c8e40:	7e 19                	jle    5c8e5b
  5c8e42:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e49:	74 09                	je     5c8e54
  5c8e4b:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c8e52:	75 07                	jne    5c8e5b
  5c8e54:	b8 01 00 00 00       	mov    eax,0x1
  5c8e59:	eb 05                	jmp    5c8e60
  5c8e5b:	b8 00 00 00 00       	mov    eax,0x0
  5c8e60:	84 c0                	test   al,al
  5c8e62:	0f 84 94 09 00 00    	je     5c97fc
  5c8e68:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e6f:	75 5a                	jne    5c8ecb
  5c8e71:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8e78:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8e7e:	be 3a 01 00 00       	mov    esi,0x13a
  5c8e83:	48 89 c7             	mov    rdi,rax
  5c8e86:	e8 af b9 f0 ff       	call   4d483a
  5c8e8b:	89 c1                	mov    ecx,eax
  5c8e8d:	0f af 8d 8c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x274]
  5c8e94:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8e99:	89 c8                	mov    eax,ecx
  5c8e9b:	f7 ea                	imul   edx
  5c8e9d:	c1 fa 05             	sar    edx,0x5
  5c8ea0:	89 c8                	mov    eax,ecx
  5c8ea2:	c1 f8 1f             	sar    eax,0x1f
  5c8ea5:	89 d1                	mov    ecx,edx
  5c8ea7:	29 c1                	sub    ecx,eax
  5c8ea9:	89 c8                	mov    eax,ecx
  5c8eab:	89 85 b8 fd ff ff    	mov    DWORD PTR [rbp-0x248],eax
  5c8eb1:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c8eb7:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c8ebd:	89 d3                	mov    ebx,edx
  5c8ebf:	29 c3                	sub    ebx,eax
  5c8ec1:	89 d8                	mov    eax,ebx
  5c8ec3:	89 85 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],eax
  5c8ec9:	eb 58                	jmp    5c8f23
  5c8ecb:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8ed2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8ed8:	be 3a 01 00 00       	mov    esi,0x13a
  5c8edd:	48 89 c7             	mov    rdi,rax
  5c8ee0:	e8 55 b9 f0 ff       	call   4d483a
  5c8ee5:	89 c1                	mov    ecx,eax
  5c8ee7:	0f af 8d 8c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x274]
  5c8eee:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8ef3:	89 c8                	mov    eax,ecx
  5c8ef5:	f7 ea                	imul   edx
  5c8ef7:	c1 fa 05             	sar    edx,0x5
  5c8efa:	89 c8                	mov    eax,ecx
  5c8efc:	c1 f8 1f             	sar    eax,0x1f
  5c8eff:	89 d1                	mov    ecx,edx
  5c8f01:	29 c1                	sub    ecx,eax
  5c8f03:	89 c8                	mov    eax,ecx
  5c8f05:	89 85 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],eax
  5c8f0b:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c8f11:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c8f17:	89 d3                	mov    ebx,edx
  5c8f19:	29 c3                	sub    ebx,eax
  5c8f1b:	89 d8                	mov    eax,ebx
  5c8f1d:	89 85 b8 fd ff ff    	mov    DWORD PTR [rbp-0x248],eax
  5c8f23:	c7 85 bc fd ff ff 00 	mov    DWORD PTR [rbp-0x244],0x0
  5c8f2a:	00 00 00
  5c8f2d:	c7 85 c0 fd ff ff 00 	mov    DWORD PTR [rbp-0x240],0x0
  5c8f34:	00 00 00
  5c8f37:	c7 85 c4 fd ff ff 00 	mov    DWORD PTR [rbp-0x23c],0x0
  5c8f3e:	00 00 00
  5c8f41:	c7 85 c8 fd ff ff 00 	mov    DWORD PTR [rbp-0x238],0x0
  5c8f48:	00 00 00
  5c8f4b:	c7 85 cc fd ff ff 00 	mov    DWORD PTR [rbp-0x234],0x0
  5c8f52:	00 00 00
  5c8f55:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8f5c:	48 89 c7             	mov    rdi,rax
  5c8f5f:	e8 8a 0f ef ff       	call   4b9eee
  5c8f64:	85 c0                	test   eax,eax
  5c8f66:	74 63                	je     5c8fcb
  5c8f68:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8f6f:	48 89 c7             	mov    rdi,rax
  5c8f72:	e8 77 0f ef ff       	call   4b9eee
  5c8f77:	85 c0                	test   eax,eax
  5c8f79:	74 50                	je     5c8fcb
  5c8f7b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8f82:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5c8f89:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8f90:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8f97:	66 39 c2             	cmp    dx,ax
  5c8f9a:	7e 2f                	jle    5c8fcb
  5c8f9c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8fa3:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8faa:	66 83 f8 4f          	cmp    ax,0x4f
  5c8fae:	7e 1b                	jle    5c8fcb
  5c8fb0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8fb7:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8fbe:	66 83 f8 4a          	cmp    ax,0x4a
  5c8fc2:	7e 07                	jle    5c8fcb
  5c8fc4:	b8 01 00 00 00       	mov    eax,0x1
  5c8fc9:	eb 05                	jmp    5c8fd0
  5c8fcb:	b8 00 00 00 00       	mov    eax,0x0
  5c8fd0:	84 c0                	test   al,al
  5c8fd2:	74 58                	je     5c902c
  5c8fd4:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8fdb:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8fe2:	0f bf d0             	movsx  edx,ax
  5c8fe5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8fec:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8ff3:	98                   	cwde
  5c8ff4:	89 d1                	mov    ecx,edx
  5c8ff6:	29 c1                	sub    ecx,eax
  5c8ff8:	89 c8                	mov    eax,ecx
  5c8ffa:	89 85 d4 fd ff ff    	mov    DWORD PTR [rbp-0x22c],eax
  5c9000:	8b 95 d4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x22c]
  5c9006:	89 d0                	mov    eax,edx
  5c9008:	01 c0                	add    eax,eax
  5c900a:	01 d0                	add    eax,edx
  5c900c:	89 85 c4 fd ff ff    	mov    DWORD PTR [rbp-0x23c],eax
  5c9012:	83 85 c4 fd ff ff 07 	add    DWORD PTR [rbp-0x23c],0x7
  5c9019:	83 bd c4 fd ff ff 19 	cmp    DWORD PTR [rbp-0x23c],0x19
  5c9020:	7e 0a                	jle    5c902c
  5c9022:	c7 85 c4 fd ff ff 19 	mov    DWORD PTR [rbp-0x23c],0x19
  5c9029:	00 00 00
  5c902c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9033:	48 89 c7             	mov    rdi,rax
  5c9036:	e8 b3 0e ef ff       	call   4b9eee
  5c903b:	85 c0                	test   eax,eax
  5c903d:	74 1a                	je     5c9059
  5c903f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9046:	48 89 c7             	mov    rdi,rax
  5c9049:	e8 a0 0e ef ff       	call   4b9eee
  5c904e:	85 c0                	test   eax,eax
  5c9050:	74 07                	je     5c9059
  5c9052:	b8 01 00 00 00       	mov    eax,0x1
  5c9057:	eb 05                	jmp    5c905e
  5c9059:	b8 00 00 00 00       	mov    eax,0x0
  5c905e:	84 c0                	test   al,al
  5c9060:	74 40                	je     5c90a2
  5c9062:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9069:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c906f:	be d6 01 00 00       	mov    esi,0x1d6
  5c9074:	48 89 c7             	mov    rdi,rax
  5c9077:	e8 be b7 f0 ff       	call   4d483a
  5c907c:	89 85 cc fd ff ff    	mov    DWORD PTR [rbp-0x234],eax
  5c9082:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9089:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c908f:	be d7 01 00 00       	mov    esi,0x1d7
  5c9094:	48 89 c7             	mov    rdi,rax
  5c9097:	e8 9e b7 f0 ff       	call   4d483a
  5c909c:	89 85 c8 fd ff ff    	mov    DWORD PTR [rbp-0x238],eax
  5c90a2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c90a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c90af:	be 1b 00 00 00       	mov    esi,0x1b
  5c90b4:	48 89 c7             	mov    rdi,rax
  5c90b7:	e8 7e b7 f0 ff       	call   4d483a
  5c90bc:	89 c3                	mov    ebx,eax
  5c90be:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c90c5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c90cb:	be d1 00 00 00       	mov    esi,0xd1
  5c90d0:	48 89 c7             	mov    rdi,rax
  5c90d3:	e8 62 b7 f0 ff       	call   4d483a
  5c90d8:	ba 64 00 00 00       	mov    edx,0x64
  5c90dd:	89 d1                	mov    ecx,edx
  5c90df:	29 c1                	sub    ecx,eax
  5c90e1:	89 c8                	mov    eax,ecx
  5c90e3:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c90e9:	2b 85 cc fd ff ff    	sub    eax,DWORD PTR [rbp-0x234]
  5c90ef:	89 d9                	mov    ecx,ebx
  5c90f1:	0f af c8             	imul   ecx,eax
  5c90f4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c90f9:	89 c8                	mov    eax,ecx
  5c90fb:	f7 ea                	imul   edx
  5c90fd:	c1 fa 05             	sar    edx,0x5
  5c9100:	89 c8                	mov    eax,ecx
  5c9102:	c1 f8 1f             	sar    eax,0x1f
  5c9105:	89 d1                	mov    ecx,edx
  5c9107:	29 c1                	sub    ecx,eax
  5c9109:	89 c8                	mov    eax,ecx
  5c910b:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c9111:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9118:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c911e:	be 1a 00 00 00       	mov    esi,0x1a
  5c9123:	48 89 c7             	mov    rdi,rax
  5c9126:	e8 0f b7 f0 ff       	call   4d483a
  5c912b:	89 c3                	mov    ebx,eax
  5c912d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9134:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c913a:	be d1 00 00 00       	mov    esi,0xd1
  5c913f:	48 89 c7             	mov    rdi,rax
  5c9142:	e8 f3 b6 f0 ff       	call   4d483a
  5c9147:	ba 64 00 00 00       	mov    edx,0x64
  5c914c:	89 d1                	mov    ecx,edx
  5c914e:	29 c1                	sub    ecx,eax
  5c9150:	89 c8                	mov    eax,ecx
  5c9152:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c9158:	2b 85 c8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x238]
  5c915e:	89 d9                	mov    ecx,ebx
  5c9160:	0f af c8             	imul   ecx,eax
  5c9163:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9168:	89 c8                	mov    eax,ecx
  5c916a:	f7 ea                	imul   edx
  5c916c:	c1 fa 05             	sar    edx,0x5
  5c916f:	89 c8                	mov    eax,ecx
  5c9171:	c1 f8 1f             	sar    eax,0x1f
  5c9174:	89 d1                	mov    ecx,edx
  5c9176:	29 c1                	sub    ecx,eax
  5c9178:	89 c8                	mov    eax,ecx
  5c917a:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9180:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9187:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c918d:	be 9e 00 00 00       	mov    esi,0x9e
  5c9192:	48 89 c7             	mov    rdi,rax
  5c9195:	e8 a0 b6 f0 ff       	call   4d483a
  5c919a:	89 c2                	mov    edx,eax
  5c919c:	0f af 95 b4 fd ff ff 	imul   edx,DWORD PTR [rbp-0x24c]
  5c91a3:	b8 64 00 00 00       	mov    eax,0x64
  5c91a8:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c91ae:	2b 85 cc fd ff ff    	sub    eax,DWORD PTR [rbp-0x234]
  5c91b4:	89 d1                	mov    ecx,edx
  5c91b6:	0f af c8             	imul   ecx,eax
  5c91b9:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c91be:	89 c8                	mov    eax,ecx
  5c91c0:	f7 ea                	imul   edx
  5c91c2:	c1 fa 0c             	sar    edx,0xc
  5c91c5:	89 c8                	mov    eax,ecx
  5c91c7:	c1 f8 1f             	sar    eax,0x1f
  5c91ca:	89 d1                	mov    ecx,edx
  5c91cc:	29 c1                	sub    ecx,eax
  5c91ce:	89 c8                	mov    eax,ecx
  5c91d0:	01 85 bc fd ff ff    	add    DWORD PTR [rbp-0x244],eax
  5c91d6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c91dd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c91e3:	be 9d 00 00 00       	mov    esi,0x9d
  5c91e8:	48 89 c7             	mov    rdi,rax
  5c91eb:	e8 4a b6 f0 ff       	call   4d483a
  5c91f0:	89 c2                	mov    edx,eax
  5c91f2:	0f af 95 b8 fd ff ff 	imul   edx,DWORD PTR [rbp-0x248]
  5c91f9:	b8 64 00 00 00       	mov    eax,0x64
  5c91fe:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c9204:	2b 85 c8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x238]
  5c920a:	89 d1                	mov    ecx,edx
  5c920c:	0f af c8             	imul   ecx,eax
  5c920f:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c9214:	89 c8                	mov    eax,ecx
  5c9216:	f7 ea                	imul   edx
  5c9218:	c1 fa 0c             	sar    edx,0xc
  5c921b:	89 c8                	mov    eax,ecx
  5c921d:	c1 f8 1f             	sar    eax,0x1f
  5c9220:	89 d1                	mov    ecx,edx
  5c9222:	29 c1                	sub    ecx,eax
  5c9224:	89 c8                	mov    eax,ecx
  5c9226:	01 85 c0 fd ff ff    	add    DWORD PTR [rbp-0x240],eax
  5c922c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9233:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9239:	83 f8 05             	cmp    eax,0x5
  5c923c:	0f 85 e6 00 00 00    	jne    5c9328
  5c9242:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9249:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c924f:	83 f8 05             	cmp    eax,0x5
  5c9252:	0f 85 d0 00 00 00    	jne    5c9328
  5c9258:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c925e:	6b c8 55             	imul   ecx,eax,0x55
  5c9261:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9266:	89 c8                	mov    eax,ecx
  5c9268:	f7 ea                	imul   edx
  5c926a:	c1 fa 05             	sar    edx,0x5
  5c926d:	89 c8                	mov    eax,ecx
  5c926f:	c1 f8 1f             	sar    eax,0x1f
  5c9272:	89 d1                	mov    ecx,edx
  5c9274:	29 c1                	sub    ecx,eax
  5c9276:	89 c8                	mov    eax,ecx
  5c9278:	3b 85 bc fd ff ff    	cmp    eax,DWORD PTR [rbp-0x244]
  5c927e:	7d 26                	jge    5c92a6
  5c9280:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9286:	6b c8 55             	imul   ecx,eax,0x55
  5c9289:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c928e:	89 c8                	mov    eax,ecx
  5c9290:	f7 ea                	imul   edx
  5c9292:	c1 fa 05             	sar    edx,0x5
  5c9295:	89 c8                	mov    eax,ecx
  5c9297:	c1 f8 1f             	sar    eax,0x1f
  5c929a:	89 d1                	mov    ecx,edx
  5c929c:	29 c1                	sub    ecx,eax
  5c929e:	89 c8                	mov    eax,ecx
  5c92a0:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c92a6:	b8 00 00 00 00       	mov    eax,0x0
  5c92ab:	83 bd bc fd ff ff 00 	cmp    DWORD PTR [rbp-0x244],0x0
  5c92b2:	0f 49 85 bc fd ff ff 	cmovns eax,DWORD PTR [rbp-0x244]
  5c92b9:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c92bf:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c92c5:	6b c8 55             	imul   ecx,eax,0x55
  5c92c8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c92cd:	89 c8                	mov    eax,ecx
  5c92cf:	f7 ea                	imul   edx
  5c92d1:	c1 fa 05             	sar    edx,0x5
  5c92d4:	89 c8                	mov    eax,ecx
  5c92d6:	c1 f8 1f             	sar    eax,0x1f
  5c92d9:	89 d1                	mov    ecx,edx
  5c92db:	29 c1                	sub    ecx,eax
  5c92dd:	89 c8                	mov    eax,ecx
  5c92df:	3b 85 c0 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x240]
  5c92e5:	7d 26                	jge    5c930d
  5c92e7:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c92ed:	6b c8 55             	imul   ecx,eax,0x55
  5c92f0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c92f5:	89 c8                	mov    eax,ecx
  5c92f7:	f7 ea                	imul   edx
  5c92f9:	c1 fa 05             	sar    edx,0x5
  5c92fc:	89 c8                	mov    eax,ecx
  5c92fe:	c1 f8 1f             	sar    eax,0x1f
  5c9301:	89 d1                	mov    ecx,edx
  5c9303:	29 c1                	sub    ecx,eax
  5c9305:	89 c8                	mov    eax,ecx
  5c9307:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c930d:	b8 00 00 00 00       	mov    eax,0x0
  5c9312:	83 bd c0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x240],0x0
  5c9319:	0f 49 85 c0 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x240]
  5c9320:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9326:	eb 76                	jmp    5c939e
  5c9328:	b8 00 00 00 00       	mov    eax,0x0
  5c932d:	83 bd c0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x240],0x0
  5c9334:	0f 49 85 c0 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x240]
  5c933b:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9341:	b8 00 00 00 00       	mov    eax,0x0
  5c9346:	83 bd bc fd ff ff 00 	cmp    DWORD PTR [rbp-0x244],0x0
  5c934d:	0f 49 85 bc fd ff ff 	cmovns eax,DWORD PTR [rbp-0x244]
  5c9354:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c935a:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c9360:	3b 85 b8 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x248]
  5c9366:	7d 08                	jge    5c9370
  5c9368:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c936e:	eb 06                	jmp    5c9376
  5c9370:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c9376:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c937c:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c9382:	3b 85 b4 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x24c]
  5c9388:	7d 08                	jge    5c9392
  5c938a:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c9390:	eb 06                	jmp    5c9398
  5c9392:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9398:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c939e:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c93a4:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  5c93aa:	89 d3                	mov    ebx,edx
  5c93ac:	29 c3                	sub    ebx,eax
  5c93ae:	89 d8                	mov    eax,ebx
  5c93b0:	03 85 b8 fd ff ff    	add    eax,DWORD PTR [rbp-0x248]
  5c93b6:	2b 85 c0 fd ff ff    	sub    eax,DWORD PTR [rbp-0x240]
  5c93bc:	48 98                	cdqe
  5c93be:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
