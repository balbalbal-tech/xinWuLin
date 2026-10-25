
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f578d6:
  f578d6:	55                   	push   rbp
  f578d7:	48 89 e5             	mov    rbp,rsp
  f578da:	48 81 ec 90 00 00 00 	sub    rsp,0x90
  f578e1:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  f578e5:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  f578e9:	48 89 95 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdx
  f578f0:	48 89 8d 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rcx
  f578f7:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  f578fe:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f57905:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  f57909:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5790c:	3c 5b                	cmp    al,0x5b
  f5790e:	74 34                	je     f57944
  f57910:	c6 45 90 5b          	mov    BYTE PTR [rbp-0x70],0x5b
  f57914:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  f57918:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  f5791c:	48 83 c2 01          	add    rdx,0x1
  f57920:	48 89 c6             	mov    rsi,rax
  f57923:	48 89 d7             	mov    rdi,rdx
  f57926:	e8 bd 3a 4f ff       	call   44b3e8
  f5792b:	48 8d 45 90          	lea    rax,[rbp-0x70]
  f5792f:	48 83 c0 01          	add    rax,0x1
  f57933:	48 8d 35 a4 45 62 00 	lea    rsi,[rip+0x6245a4]        # 157bede
  f5793a:	48 89 c7             	mov    rdi,rax
  f5793d:	e8 c6 3f 4f ff       	call   44b908
  f57942:	eb 13                	jmp    f57957
  f57944:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  f57948:	48 8d 45 90          	lea    rax,[rbp-0x70]
  f5794c:	48 89 d6             	mov    rsi,rdx
  f5794f:	48 89 c7             	mov    rdi,rax
  f57952:	e8 91 3a 4f ff       	call   44b3e8
  f57957:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f5795b:	48 83 c0 08          	add    rax,0x8
  f5795f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f57963:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57967:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f5796b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f5796f:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  f57973:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57977:	48 89 d6             	mov    rsi,rdx
  f5797a:	48 89 c7             	mov    rdi,rax
  f5797d:	e8 cc fa ff ff       	call   f5744e
  f57982:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f57985:	eb 1f                	jmp    f579a6
  f57987:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5798b:	8b 00                	mov    eax,DWORD PTR [rax]
  f5798d:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f57990:	74 22                	je     f579b4
  f57992:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57996:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5799a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f5799e:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f579a2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f579a6:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f579ab:	0f 95 c0             	setne  al
  f579ae:	84 c0                	test   al,al
  f579b0:	75 d5                	jne    f57987
  f579b2:	eb 01                	jmp    f579b5
  f579b4:	90                   	nop
  f579b5:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f579ba:	0f 85 92 00 00 00    	jne    f57a52
  f579c0:	48 8d 45 90          	lea    rax,[rbp-0x70]
  f579c4:	48 89 c7             	mov    rdi,rax
  f579c7:	e8 0c 3a 4f ff       	call   44b3d8
  f579cc:	83 c0 01             	add    eax,0x1
  f579cf:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f579d2:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f579d6:	48 83 c0 48          	add    rax,0x48
  f579da:	be 38 00 00 00       	mov    esi,0x38
  f579df:	48 89 c7             	mov    rdi,rax
  f579e2:	e8 93 93 00 00       	call   f60d7a
  f579e7:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f579eb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f579ef:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f579f3:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f579f6:	89 c6                	mov    esi,eax
  f579f8:	48 89 d7             	mov    rdi,rdx
  f579fb:	e8 7a 93 00 00       	call   f60d7a
  f57a00:	48 89 c2             	mov    rdx,rax
  f57a03:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a07:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f57a0b:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  f57a0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a12:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f57a16:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
  f57a1a:	48 89 ce             	mov    rsi,rcx
  f57a1d:	48 89 c7             	mov    rdi,rax
  f57a20:	e8 2c 90 00 00       	call   f60a51
  f57a25:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a29:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f57a2c:	89 10                	mov    DWORD PTR [rax],edx
  f57a2e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a32:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  f57a39:	00 
  f57a3a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a3e:	48 c7 40 30 00 00 00 	mov    QWORD PTR [rax+0x30],0x0
  f57a45:	00 
  f57a46:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57a4a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f57a4e:	48 89 50 30          	mov    QWORD PTR [rax+0x30],rdx
  f57a52:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57a56:	48 83 c0 10          	add    rax,0x10
  f57a5a:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f57a5e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57a62:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f57a66:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57a6a:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  f57a71:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57a75:	48 89 d6             	mov    rsi,rdx
  f57a78:	48 89 c7             	mov    rdi,rax
  f57a7b:	e8 ce f9 ff ff       	call   f5744e
  f57a80:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f57a83:	eb 1f                	jmp    f57aa4
  f57a85:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57a89:	8b 00                	mov    eax,DWORD PTR [rax]
  f57a8b:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f57a8e:	74 22                	je     f57ab2
  f57a90:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57a94:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f57a98:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57a9c:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f57aa0:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57aa4:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f57aa9:	0f 95 c0             	setne  al
  f57aac:	84 c0                	test   al,al
  f57aae:	75 d5                	jne    f57a85
  f57ab0:	eb 01                	jmp    f57ab3
  f57ab2:	90                   	nop
  f57ab3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f57ab8:	0f 85 e0 00 00 00    	jne    f57b9e
  f57abe:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57ac2:	48 83 c0 48          	add    rax,0x48
  f57ac6:	be 20 00 00 00       	mov    esi,0x20
  f57acb:	48 89 c7             	mov    rdi,rax
  f57ace:	e8 a7 92 00 00       	call   f60d7a
  f57ad3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57ad7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  f57ade:	48 89 c7             	mov    rdi,rax
  f57ae1:	e8 f2 38 4f ff       	call   44b3d8
  f57ae6:	83 c0 01             	add    eax,0x1
  f57ae9:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f57aec:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57af0:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f57af4:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f57af7:	89 c6                	mov    esi,eax
  f57af9:	48 89 d7             	mov    rdi,rdx
  f57afc:	e8 79 92 00 00       	call   f60d7a
  f57b01:	48 89 c2             	mov    rdx,rax
  f57b04:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b08:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f57b0c:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  f57b0f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b13:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f57b17:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  f57b1e:	48 89 ce             	mov    rsi,rcx
  f57b21:	48 89 c7             	mov    rdi,rax
  f57b24:	e8 28 8f 00 00       	call   f60a51
  f57b29:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  f57b30:	48 89 c7             	mov    rdi,rax
  f57b33:	e8 a0 38 4f ff       	call   44b3d8
  f57b38:	83 c0 01             	add    eax,0x1
  f57b3b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f57b3e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57b42:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f57b46:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f57b49:	89 c6                	mov    esi,eax
  f57b4b:	48 89 d7             	mov    rdi,rdx
  f57b4e:	e8 27 92 00 00       	call   f60d7a
  f57b53:	48 89 c2             	mov    rdx,rax
  f57b56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b5a:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f57b5e:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  f57b61:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b65:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f57b69:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  f57b70:	48 89 ce             	mov    rsi,rcx
  f57b73:	48 89 c7             	mov    rdi,rax
  f57b76:	e8 d6 8e 00 00       	call   f60a51
  f57b7b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b7f:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f57b82:	89 10                	mov    DWORD PTR [rax],edx
  f57b84:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57b88:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  f57b8f:	00 
  f57b90:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57b94:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f57b98:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f57b9c:	eb 6d                	jmp    f57c0b
  f57b9e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57ba2:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f57ba6:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  f57baa:	48 83 c2 48          	add    rdx,0x48
  f57bae:	48 89 c6             	mov    rsi,rax
  f57bb1:	48 89 d7             	mov    rdi,rdx
  f57bb4:	e8 59 92 00 00       	call   f60e12
  f57bb9:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  f57bc0:	48 89 c7             	mov    rdi,rax
  f57bc3:	e8 10 38 4f ff       	call   44b3d8
  f57bc8:	83 c0 01             	add    eax,0x1
  f57bcb:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f57bce:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57bd2:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f57bd6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f57bd9:	89 c6                	mov    esi,eax
  f57bdb:	48 89 d7             	mov    rdi,rdx
  f57bde:	e8 97 91 00 00       	call   f60d7a
  f57be3:	48 89 c2             	mov    rdx,rax
  f57be6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57bea:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f57bee:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  f57bf1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57bf5:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f57bf9:	48 8b 8d 70 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x90]
  f57c00:	48 89 ce             	mov    rsi,rcx
  f57c03:	48 89 c7             	mov    rdi,rax
  f57c06:	e8 46 8e 00 00       	call   f60a51
  f57c0b:	b8 01 00 00 00       	mov    eax,0x1
  f57c10:	c9                   	leave
  f57c11:	c3                   	ret
